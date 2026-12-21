using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Localization;
using OtaiDesk.Shared;

namespace OtaiDesk.Services;

public sealed class DeskService(OtaiDeskDb db, TimeProvider clock, WordingCache wording, DeskDbGate gate, WordingShare wordingShare)
{
    public const string ApiActorEmail = "api@helpdesk.local";
    public const string DemoAgentEmail = "agent@demo.openticketai.com";
    public static readonly Guid DefaultOrgId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    public static readonly Guid ApiActorId = Guid.Parse("00000000-0000-0000-0000-000000000110");
    public static readonly Guid BackupAdminId = Guid.Parse("00000000-0000-0000-0000-000000000111");

    public async Task EnsureSeed(bool seedDemo)
    {
        await using var hold = await gate.EnterAsync();
        await EnsureOidcSubject();
        await EnsurePackageInstalls();
        await EnsureTextOverrides();
        await EnsureFieldColumns();
        await EnsureArchiveColumns();
        await EnsureSkinColumns();
        await EnsureProfileColumns();
        await EnsureDesign(Designs.LightForrest, "Light forrest", DesignColors.LightForrest, null);
        await EnsureDesign(Designs.DarkForrest, "Dark forrest", DesignColors.DarkForrest, null);
        await EnsureDesign(Designs.DarkOtai, "Dark OTAI", DesignColors.DarkOtai, null);
        await EnsurePrivilegeColumn();
        foreach (var spec in Rights.Catalog)
        {
            var row = await db.Rights.FirstOrDefaultAsync(item => item.Name == spec.Name);
            if (row is null)
            {
                db.Rights.Add(new RightRow { Id = Guid.NewGuid(), Name = spec.Name, Description = spec.Description });
            }
            else if (row.Description.Length == 0)
            {
                row.Description = spec.Description;
            }
        }
        await db.SaveChangesAsync();
        foreach (var (roleName, rightNames) in Rights.ByRole)
        {
            var role = await db.Roles.Include(row => row.Rights).FirstOrDefaultAsync(row => row.Name == roleName);
            if (role is null)
            {
                role = new RoleRow { Id = Guid.NewGuid(), Name = roleName };
                var rights = await db.Rights.Where(row => rightNames.Contains(row.Name)).ToListAsync();
                role.Rights.AddRange(rights);
                db.Roles.Add(role);
                continue;
            }
            if (role.Rights.Count == 0)
            {
                continue;
            }
            var held = role.Rights.Select(row => row.Name).ToHashSet();
            var missingNames = rightNames.Where(name => !held.Contains(name) && PrivilegeCatalog.Follows(name, held)).ToArray();
            if (missingNames.Length == 0)
            {
                continue;
            }
            var missing = await db.Rights.Where(row => missingNames.Contains(row.Name)).ToListAsync();
            role.Rights.AddRange(missing);
        }
        if (!await db.Organizations.AnyAsync(row => row.Id == DefaultOrgId))
        {
            db.Organizations.Add(new OrganizationRow { Id = DefaultOrgId, Name = "Default Org", Slug = "default" });
        }
        await db.SaveChangesAsync();
        await EnsureDefinitions(DefaultOrgId);
        await EnsureAttributePrivileges(DefaultOrgId);
        if (!await db.Users.AnyAsync(row => row.Id == ApiActorId))
        {
            var admin = await Role("admin");
            db.Users.Add(new UserRow
            {
                Id = ApiActorId,
                OrganizationId = DefaultOrgId,
                Email = ApiActorEmail,
                DisplayName = "API token",
                FirstName = "API",
                LastName = "token",
                PasswordHash = "oidc",
                IsActive = true,
                DesignId = Designs.LightForrest,
                Roles = [admin],
            });
        }
        if (seedDemo)
        {
            await SeedDemo();
        }
        await db.SaveChangesAsync();
    }

    public async Task<Actor> PersonFromOidc(string subject, string email, string name)
    {
        await using var hold = await gate.EnterAsync();
        var oidcSubject = Required(subject, "subject");
        var mail = Required(email, "email");
        var displayName = Required(name, "name");
        var user = await Users().FirstOrDefaultAsync(row => row.OidcSubject == oidcSubject);
        if (user is null)
        {
            user = await Users().FirstOrDefaultAsync(row => row.Email == mail);
            if (user is not null && user.OidcSubject is not null && user.OidcSubject != oidcSubject)
            {
                throw new OtaiDeskRejectedException("This email is already linked to another sign-in");
            }
            if (user is not null)
            {
                user.OidcSubject = oidcSubject;
            }
        }
        if (user is null)
        {
            var role = await Role("employee");
            var (firstName, lastName) = SplitName(displayName);
            user = new UserRow
            {
                Id = Guid.NewGuid(),
                OrganizationId = DefaultOrgId,
                Email = mail,
                OidcSubject = oidcSubject,
                DisplayName = displayName,
                FirstName = firstName,
                LastName = lastName,
                PasswordHash = "oidc",
                IsActive = true,
                DesignId = Designs.LightForrest,
                Roles = [role],
            };
            db.Users.Add(user);
        }
        if (!user.IsActive)
        {
            throw new OtaiDeskRejectedException("Sign-in rejected.");
        }
        await db.SaveChangesAsync();
        return ToActor(user);
    }

    private IQueryable<UserRow> Users() => db.Users.Include(row => row.Roles).ThenInclude(row => row.Rights);

    public async Task<Actor?> ActorById(Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var user = await db.Users.Include(row => row.Roles).ThenInclude(row => row.Rights).FirstOrDefaultAsync(row => row.Id == id && row.IsActive);
        return user is null ? null : ToActor(user);
    }

    public async Task<Actor?> ActorByEmail(string email)
    {
        await using var hold = await gate.EnterAsync();
        var user = await db.Users.Include(row => row.Roles).ThenInclude(row => row.Rights).FirstOrDefaultAsync(row => row.Email == email && row.IsActive);
        return user is null ? null : ToActor(user);
    }

    public async Task<Actor> BackupAdmin()
    {
        await using var hold = await gate.EnterAsync();
        var user = await Users().FirstOrDefaultAsync(row => row.Id == BackupAdminId);
        if (user is null)
        {
            var admin = await Role("admin");
            user = new UserRow
            {
                Id = BackupAdminId,
                OrganizationId = DefaultOrgId,
                Email = "backup-admin@desk.local",
                OidcSubject = "backup-admin",
                DisplayName = "Backup admin",
                FirstName = "Backup",
                LastName = "admin",
                PasswordHash = "backup",
                IsActive = true,
                DesignId = Designs.LightForrest,
                Roles = [admin],
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }
        if (!user.IsActive)
        {
            throw new OtaiDeskRejectedException("Sign-in rejected.");
        }
        return ToActor(user);
    }

    public async Task<DesignRow> DesignFor(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        var design = await db.Designs.FirstOrDefaultAsync(row => row.Id == actor.DesignId);
        if (design is null)
        {
            throw new OtaiDeskRejectedException($"Unknown skin: {actor.DesignId}");
        }
        return design;
    }

    public async Task<IReadOnlyList<DesignRow>> DesignsFor(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await db.Designs.Where(row => row.ArchivedAt == null && (row.IsBuiltIn || row.OwnerUserId == actor.Id)).OrderBy(row => row.Name).ToListAsync();
    }

    public async Task<DesignRow> CreateDesign(Actor actor, string name, DesignColors colors)
    {
        await using var hold = await gate.EnterAsync();
        var trimmed = name.Trim();
        if (trimmed.Length == 0 || Designs.IsBuiltIn(trimmed))
        {
            throw new OtaiDeskRejectedException("Skin name is not available.");
        }
        var row = new DesignRow
        {
            Id = "user-" + Guid.NewGuid().ToString("n"),
            Name = trimmed,
            IsBuiltIn = false,
            OwnerUserId = actor.Id,
            Bg = colors.Bg,
            Surface = colors.Surface,
            Border = colors.Border,
            Text = colors.Text,
            TextDim = colors.TextDim,
            Accent = colors.Accent,
            Radius = colors.Radius,
            Space = colors.Space,
        };
        db.Designs.Add(row);
        await db.SaveChangesAsync();
        return row;
    }

    public async Task<DesignRow> UpdateDesign(Actor actor, string id, string name, DesignColors colors)
    {
        await using var hold = await gate.EnterAsync();
        var row = await OwnedDesign(actor, id);
        var trimmed = name.Trim();
        if (trimmed.Length == 0 || Designs.IsBuiltIn(trimmed))
        {
            throw new OtaiDeskRejectedException("Skin name is not available.");
        }
        row.Name = trimmed;
        row.Bg = colors.Bg;
        row.Surface = colors.Surface;
        row.Border = colors.Border;
        row.Text = colors.Text;
        row.TextDim = colors.TextDim;
        row.Accent = colors.Accent;
        row.Radius = colors.Radius;
        row.Space = colors.Space;
        await db.SaveChangesAsync();
        return row;
    }

    public async Task ArchiveDesign(Actor actor, string id)
    {
        await using var hold = await gate.EnterAsync();
        var row = await OwnedDesign(actor, id);
        if (actor.DesignId == row.Id)
        {
            throw new OtaiDeskRejectedException("Switch to another skin before archiving this one.");
        }
        row.ArchivedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
    }

    public async Task SelectDesign(Actor actor, string designId)
    {
        await using var hold = await gate.EnterAsync();
        var design = await db.Designs.FirstOrDefaultAsync(row => row.Id == designId && row.ArchivedAt == null);
        if (design is null || (!design.IsBuiltIn && design.OwnerUserId != actor.Id))
        {
            throw new OtaiDeskRejectedException($"Unknown skin: {designId}");
        }
        var user = await db.Users.FirstAsync(row => row.Id == actor.Id);
        user.DesignId = design.Id;
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<AttributeDefinitionRow>> ListDefinitions(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await Definitions(actor.OrganizationId);
    }

    public async Task<AttributeDefinitionRow> CreateDefinition(Actor actor, string name, string label, string description, string kind, string inputKind, string viewKind, string groupName, bool required, string? options)
    {
        await using var hold = await gate.EnterAsync();
        if (!AttributeKinds.All.Contains(kind) || AttributeKinds.TicketColumns.Contains(name.Trim()))
        {
            throw new OtaiDeskRejectedException($"Unknown attribute kind or reserved name: {name}");
        }
        FieldCatalog.RequirePair(kind, inputKind, viewKind);
        var row = new AttributeDefinitionRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = actor.OrganizationId,
            Name = Required(name, "name"),
            Label = Required(label, "label"),
            Description = Required(description, "description"),
            ValueKind = kind,
            InputKind = inputKind,
            ViewKind = viewKind,
            GroupName = Required(groupName, "group"),
            Required = required,
            IsSystem = false,
            OptionsJson = OptionsJsonFor(kind, options),
        };
        db.AttributeDefinitions.Add(row);
        await db.SaveChangesAsync();
        await PrivilegeRows.EnsurePair(db, "ticket", row.Name, row.Label, null);
        return row;
    }

    public async Task UpdateDefinition(Actor actor, Guid id, string label, string description, string inputKind, string viewKind, string groupName, bool required, string? options)
    {
        await using var hold = await gate.EnterAsync();
        var row = await LiveDefinition(actor, id);
        FieldCatalog.RequirePair(row.ValueKind, inputKind, viewKind);
        row.Label = Required(label, "label");
        row.Description = Required(description, "description");
        row.InputKind = inputKind;
        row.ViewKind = viewKind;
        row.GroupName = Required(groupName, "group");
        row.Required = required;
        row.OptionsJson = OptionsJsonFor(row.ValueKind, options);
        await db.SaveChangesAsync();
    }

    public async Task ArchiveDefinition(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var row = await LiveDefinition(actor, id);
        row.ArchivedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<UserRow>> ListUsers(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await db.Users.Include(row => row.Roles).Include(row => row.Design).Where(row => row.OrganizationId == actor.OrganizationId && row.IsActive).OrderBy(row => row.Email).ToListAsync();
    }

    public async Task<IReadOnlyList<string>> ListRoleNames()
    {
        await using var hold = await gate.EnterAsync();
        return await db.Roles.Where(row => row.ArchivedAt == null).OrderBy(row => row.Name).Select(row => row.Name).ToListAsync();
    }

    public async Task<UserRow> CreateUser(Actor actor, string email, string displayName, string roleName, string designId)
    {
        await using var hold = await gate.EnterAsync();
        var design = await db.Designs.FirstOrDefaultAsync(row => row.Id == designId && row.IsBuiltIn && row.ArchivedAt == null);
        if (design is null)
        {
            throw new OtaiDeskRejectedException($"Unknown skin: {designId}");
        }
        var role = await Role(roleName);
        var shown = Required(displayName, "display name");
        var (firstName, lastName) = SplitName(shown);
        var user = new UserRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = actor.OrganizationId,
            Email = Required(email, "email"),
            DisplayName = shown,
            FirstName = firstName,
            LastName = lastName,
            PasswordHash = "oidc",
            IsActive = true,
            DesignId = design.Id,
            Roles = [role],
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task UpdateUser(Actor actor, Guid id, string email, string displayName, string roleName, string designId)
    {
        await using var hold = await gate.EnterAsync();
        var user = await LiveUser(actor, id);
        var design = await db.Designs.FirstOrDefaultAsync(row => row.Id == designId && row.ArchivedAt == null && (row.IsBuiltIn || row.Id == user.DesignId));
        if (design is null)
        {
            throw new OtaiDeskRejectedException($"Unknown skin: {designId}");
        }
        var nextEmail = Required(email, "email");
        if (await db.Users.AnyAsync(row => row.Email == nextEmail && row.Id != id))
        {
            throw new OtaiDeskRejectedException("Email is already in use");
        }
        user.Email = nextEmail;
        user.DisplayName = Required(displayName, "display name");
        var (firstName, lastName) = SplitName(user.DisplayName);
        user.FirstName = firstName;
        user.LastName = lastName;
        user.DesignId = design.Id;
        var role = await Role(roleName);
        user.Roles.Clear();
        user.Roles.Add(role);
        await db.SaveChangesAsync();
    }

    public async Task<OwnProfile> OwnProfile(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        var user = await LiveUser(actor, actor.Id);
        return new OwnProfile(user.FirstName, user.LastName, user.Email);
    }

    public async Task UpdateOwnProfile(Actor actor, string? firstName, string? lastName, string? email)
    {
        await using var hold = await gate.EnterAsync();
        var user = await LiveUser(actor, actor.Id);
        string? nextFirst = null;
        string? nextLast = null;
        string? nextEmail = null;
        if (firstName is not null)
        {
            RequireRight(actor, Rights.ProfileFirstName, "You cannot change your first name");
            nextFirst = Required(firstName, "first name");
        }
        if (lastName is not null)
        {
            RequireRight(actor, Rights.ProfileLastName, "You cannot change your last name");
            nextLast = lastName.Trim();
        }
        if (email is not null)
        {
            RequireRight(actor, Rights.ProfileEmail, "You cannot change your email");
            nextEmail = EmailOf(email);
            if (await db.Users.AnyAsync(row => row.Email == nextEmail && row.Id != user.Id))
            {
                throw new OtaiDeskRejectedException("Email is already in use");
            }
        }
        if (nextFirst is not null)
        {
            user.FirstName = nextFirst;
        }
        if (nextLast is not null)
        {
            user.LastName = nextLast;
        }
        if (nextFirst is not null || nextLast is not null)
        {
            user.DisplayName = JoinedName(user.FirstName, user.LastName);
        }
        if (nextEmail is not null)
        {
            user.Email = nextEmail;
        }
        await db.SaveChangesAsync();
    }

    public string BeginPasswordChange(Actor actor)
    {
        RequireRight(actor, Rights.ProfilePassword, "You cannot change your password");
        return ProfilePassword.Action;
    }

    public async Task ArchiveUser(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        if (id == actor.Id || id == ApiActorId)
        {
            throw new OtaiDeskRejectedException("This user stays active");
        }
        var user = await LiveUser(actor, id);
        user.IsActive = false;
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ListedAccount>> ListAccounts(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        var rows = await db.CustomerAccounts.Where(row => row.OrganizationId == actor.OrganizationId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        return rows.Select(row => new ListedAccount(row.Id, row.Name, row.Domain, row.CreatedAt)).ToList();
    }

    public async Task<ListedAccount> CreateAccount(Actor actor, string name, string? domain)
    {
        await using var hold = await gate.EnterAsync();
        var row = new CustomerAccountRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = actor.OrganizationId,
            Name = Required(name, "name"),
            Domain = BlankToNull(domain),
            CreatedAt = clock.GetUtcNow(),
        };
        db.CustomerAccounts.Add(row);
        await db.SaveChangesAsync();
        return new ListedAccount(row.Id, row.Name, row.Domain, row.CreatedAt);
    }

    public async Task UpdateAccount(Actor actor, Guid id, string name, string? domain)
    {
        await using var hold = await gate.EnterAsync();
        var row = await LiveAccount(actor, id);
        row.Name = Required(name, "name");
        row.Domain = BlankToNull(domain);
        await db.SaveChangesAsync();
    }

    public async Task ArchiveAccount(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var row = await LiveAccount(actor, id);
        row.ArchivedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlySet<string>> InstalledPackageIds()
    {
        await using var hold = await gate.EnterAsync();
        var ids = await db.PackageInstalls.Select(row => row.Id).ToListAsync();
        return ids.ToHashSet();
    }

    public async Task<IReadOnlyList<PackageListing>> ListPackages()
    {
        await using var hold = await gate.EnterAsync();
        var installed = await InstalledPackageIds();
        return PackageCatalog.Shipped.Select(package => new PackageListing(package.Id, package.Name, package.Summary, installed.Contains(package.Id))).ToList();
    }

    public async Task InstallPackage(string id)
    {
        await using var hold = await gate.EnterAsync();
        var package = PackageCatalog.Require(id);
        var installed = await InstalledPackageIds();
        if (installed.Contains(package.Id))
        {
            return;
        }
        PackageCatalog.RequireInstall(package, installed);
        db.PackageInstalls.Add(new PackageInstallRow { Id = package.Id, InstalledAt = clock.GetUtcNow() });
        await db.SaveChangesAsync();
    }

    public async Task UninstallPackage(string id)
    {
        await using var hold = await gate.EnterAsync();
        PackageCatalog.Require(id);
        var installed = await InstalledPackageIds();
        PackageCatalog.RequireUninstall(id, installed, PackageCatalog.Shipped);
        var row = await db.PackageInstalls.FirstOrDefaultAsync(item => item.Id == id);
        if (row is null)
        {
            return;
        }
        db.PackageInstalls.Remove(row);
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<WordingLine>> Wording(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        RequireWording(actor);
        var stored = await db.TextOverrides.Where(row => row.OrganizationId == actor.OrganizationId).ToListAsync();
        return DeskTextCatalog.All().Select(name => Line(stored, name)).ToList();
    }

    public async Task SaveWording(Actor actor, string name, string english, string german)
    {
        await using var hold = await gate.EnterAsync();
        RequireWording(actor);
        if (!DeskTextCatalog.Has(name))
        {
            throw new OtaiDeskRejectedException($"Unknown string: {name}");
        }
        await Store(actor, "en", name, english, name);
        await Store(actor, "de", name, german, DeskTextCatalog.German(name));
        await db.SaveChangesAsync();
        await wordingShare.Publish();
    }

    public async Task<IReadOnlyList<ListedFaq>> ListFaqs(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        RequireRight(actor, Rights.FaqRead, "You cannot read FAQ entries");
        var rows = await db.Faqs.Where(row => row.OrganizationId == actor.OrganizationId && row.ArchivedAt == null).OrderBy(row => row.Question).ToListAsync();
        return rows.Select(row => new ListedFaq(row.Id, row.Question, row.Answer, row.UpdatedAt)).ToList();
    }

    public async Task<ListedFaq> CreateFaq(Actor actor, string question, string answer)
    {
        await using var hold = await gate.EnterAsync();
        RequireRight(actor, Rights.FaqCreate, "You cannot create FAQ entries");
        var now = clock.GetUtcNow();
        var row = new FaqRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = actor.OrganizationId,
            Question = Required(question, "question"),
            Answer = Required(answer, "answer"),
            CreatedAt = now,
            UpdatedAt = now,
        };
        db.Faqs.Add(row);
        await db.SaveChangesAsync();
        return new ListedFaq(row.Id, row.Question, row.Answer, row.UpdatedAt);
    }

    public async Task UpdateFaq(Actor actor, Guid id, string question, string answer)
    {
        await using var hold = await gate.EnterAsync();
        RequireRight(actor, Rights.FaqEdit, "You cannot edit FAQ entries");
        var row = await LiveFaq(actor, id);
        row.Question = Required(question, "question");
        row.Answer = Required(answer, "answer");
        row.UpdatedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
    }

    public async Task ArchiveFaq(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        RequireRight(actor, Rights.FaqEdit, "You cannot edit FAQ entries");
        var row = await LiveFaq(actor, id);
        row.ArchivedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
    }

    private async Task SeedDemo()
    {
        if (await db.Users.AnyAsync(row => row.Email == "admin@demo.openticketai.com"))
        {
            return;
        }
        var org = await db.Organizations.FirstAsync(row => row.Id == DefaultOrgId);
        org.Name = "Acme Demo GmbH";
        org.Slug = "demo";
        await AddDemoUser("admin@demo.openticketai.com", "Anna Admin", "admin", Designs.LightForrest);
        await AddDemoUser(DemoAgentEmail, "Max Agent", "agent", Designs.LightForrest);
        await AddDemoUser("employee@demo.openticketai.com", "Erika Employee", "employee", Designs.DarkForrest);
        await db.SaveChangesAsync();
    }

    private async Task AddDemoUser(string email, string name, string roleName, string designId)
    {
        var role = await Role(roleName);
        var (firstName, lastName) = SplitName(name);
        var user = new UserRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = DefaultOrgId,
            Email = email,
            DisplayName = name,
            FirstName = firstName,
            LastName = lastName,
            PasswordHash = "oidc",
            IsActive = true,
            DesignId = designId,
            Roles = [role],
        };
        db.Users.Add(user);
    }

    private async Task EnsureDesign(string id, string name, DesignColors colors, Guid? ownerId)
    {
        var existing = await db.Designs.FirstOrDefaultAsync(row => row.Id == id);
        if (existing is not null)
        {
            if (existing.IsBuiltIn)
            {
                existing.Radius = colors.Radius;
                existing.Space = colors.Space;
            }
            return;
        }
        db.Designs.Add(new DesignRow
        {
            Id = id,
            Name = name,
            IsBuiltIn = ownerId is null,
            OwnerUserId = ownerId,
            Bg = colors.Bg,
            Surface = colors.Surface,
            Border = colors.Border,
            Text = colors.Text,
            TextDim = colors.TextDim,
            Accent = colors.Accent,
            Radius = colors.Radius,
            Space = colors.Space,
        });
    }

    private async Task EnsureDefinitions(Guid orgId)
    {
        var seeds = new (string Name, string Label, string Kind, string Input, string View, string Group, string[]? Options)[]
        {
            ("description", "Description", "string", "textarea", "prose", "Details", null),
            ("source", "Source", "select", "select", "badge", "Classification", ["desk_chat", "email", "api", "manual"]),
            ("severity", "Severity", "select", "select", "badge", "Classification", ["sev4", "sev3", "sev2", "sev1"]),
            ("category", "Category", "string", "text", "text", "Details", null),
            ("impact", "Impact", "number", "number", "number", "Details", null),
            ("customer_visible", "Customer visible", "boolean", "checkbox", "checkbox", "Details", null),
            ("due_on", "Due on", "date", "date", "date", "Times", null),
            ("assignee", "Assignee", "user", "user", "user", "People", null),
            ("requester", "Requester", "user", "user", "user", "People", null),
            ("resolver", "Resolver", "user", "user", "user", "People", null),
            ("opened_at", "Opened at", "datetime", "timestamp", "timestamp", "Times", null),
            ("resolved_at", "Resolved at", "datetime", "timestamp", "timestamp", "Times", null),
            ("closed_at", "Closed at", "datetime", "timestamp", "timestamp", "Times", null),
        };
        var existing = await db.AttributeDefinitions.Where(row => row.OrganizationId == orgId).Select(row => row.Name).ToListAsync();
        foreach (var seed in seeds)
        {
            if (existing.Contains(seed.Name))
            {
                continue;
            }
            db.AttributeDefinitions.Add(new AttributeDefinitionRow
            {
                Id = Guid.NewGuid(),
                OrganizationId = orgId,
                Name = seed.Name,
                Label = seed.Label,
                Description = seed.Label,
                ValueKind = seed.Kind,
                InputKind = seed.Input,
                ViewKind = seed.View,
                GroupName = seed.Group,
                Required = false,
                IsSystem = true,
                OptionsJson = seed.Options is null ? null : JsonSerializer.Serialize(seed.Options),
            });
        }
        var stored = await db.AttributeDefinitions.Where(row => row.OrganizationId == orgId).ToListAsync();
        foreach (var row in stored)
        {
            if (row.InputKind.Length > 0 && row.ViewKind.Length > 0 && row.GroupName.Length > 0)
            {
                continue;
            }
            var type = FieldCatalog.RequireType(row.ValueKind);
            if (row.InputKind.Length == 0)
            {
                row.InputKind = type.PrimaryInput;
            }
            if (row.ViewKind.Length == 0)
            {
                row.ViewKind = type.PrimaryView;
            }
            if (row.GroupName.Length == 0)
            {
                row.GroupName = "Details";
            }
        }
        await db.SaveChangesAsync();
    }

    private async Task EnsureAttributePrivileges(Guid orgId)
    {
        var rows = await db.AttributeDefinitions.Where(row => row.OrganizationId == orgId && row.ArchivedAt == null).ToListAsync();
        foreach (var row in rows)
        {
            await PrivilegeRows.EnsurePair(db, "ticket", row.Name, row.Label, null);
        }
        foreach (var column in PrivilegeCatalog.TicketColumns)
        {
            await PrivilegeRows.EnsurePair(db, "ticket", column.Name, column.Label, null);
        }
    }

    private async Task EnsurePrivilegeColumn()
    {
        var names = await ColumnNames("Rights");
        if (Contains(names, "Description"))
        {
            return;
        }
        await db.Database.ExecuteSqlRawAsync(IsSqlite
            ? """ALTER TABLE "Rights" ADD COLUMN "Description" TEXT NOT NULL DEFAULT ''"""
            : """ALTER TABLE "Rights" ADD COLUMN "Description" text NOT NULL DEFAULT ''""");
    }

    private async Task EnsureProfileColumns()
    {
        var names = await ColumnNames("Users");
        if (!Contains(names, "FirstName"))
        {
            await db.Database.ExecuteSqlRawAsync(IsSqlite
                ? """ALTER TABLE "Users" ADD COLUMN "FirstName" TEXT NOT NULL DEFAULT ''"""
                : """ALTER TABLE "Users" ADD COLUMN "FirstName" text NOT NULL DEFAULT ''""");
        }
        if (!Contains(names, "LastName"))
        {
            await db.Database.ExecuteSqlRawAsync(IsSqlite
                ? """ALTER TABLE "Users" ADD COLUMN "LastName" TEXT NOT NULL DEFAULT ''"""
                : """ALTER TABLE "Users" ADD COLUMN "LastName" text NOT NULL DEFAULT ''""");
        }
        var pending = await db.Users.Where(row => row.FirstName == "" && row.LastName == "").ToListAsync();
        foreach (var user in pending)
        {
            var (firstName, lastName) = SplitName(user.DisplayName);
            user.FirstName = firstName;
            user.LastName = lastName;
        }
        if (pending.Count > 0)
        {
            await db.SaveChangesAsync();
        }
    }

    private async Task EnsureOidcSubject()
    {
        var names = await ColumnNames("Users");
        if (Contains(names, "OidcSubject"))
        {
            return;
        }
        await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Users" ADD COLUMN "OidcSubject" TEXT NULL""");
        await db.Database.ExecuteSqlRawAsync("""CREATE UNIQUE INDEX IF NOT EXISTS "IX_Users_OidcSubject" ON "Users" ("OidcSubject")""");
    }

    private static void RequireWording(Actor actor)
    {
        if (!actor.Rights.Contains(Rights.UsersManage))
        {
            throw new OtaiDeskRejectedException("You cannot change wording");
        }
    }

    private static WordingLine Line(List<TextOverrideRow> stored, string name)
    {
        var german = DeskTextCatalog.German(name);
        return new WordingLine(name, Stored(stored, "en", name) ?? name, Stored(stored, "de", name) ?? german, german);
    }

    private static string? Stored(List<TextOverrideRow> stored, string culture, string name)
    {
        return stored.FirstOrDefault(row => row.Culture == culture && row.Name == name)?.Value;
    }

    private async Task Store(Actor actor, string culture, string name, string value, string catalog)
    {
        var trimmed = value.Trim();
        var row = await db.TextOverrides.FirstOrDefaultAsync(item =>
            item.OrganizationId == actor.OrganizationId && item.Culture == culture && item.Name == name);
        if (trimmed.Length == 0 || trimmed == catalog)
        {
            if (row is not null)
            {
                db.TextOverrides.Remove(row);
            }
            wording.Clear(actor.OrganizationId, culture, name);
            return;
        }
        if (row is null)
        {
            row = new TextOverrideRow { Id = Guid.NewGuid(), OrganizationId = actor.OrganizationId, Culture = culture, Name = name, Value = trimmed };
            db.TextOverrides.Add(row);
        }
        row.Value = trimmed;
        wording.Set(actor.OrganizationId, culture, name, trimmed);
    }

    private async Task EnsureTextOverrides()
    {
        if (IsSqlite)
        {
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "TextOverrides" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_TextOverrides" PRIMARY KEY,
                    "OrganizationId" TEXT NOT NULL,
                    "Culture" TEXT NOT NULL,
                    "Name" TEXT NOT NULL,
                    "Value" TEXT NOT NULL
                )
                """);
        }
        else
        {
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "TextOverrides" (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "OrganizationId" uuid NOT NULL,
                    "Culture" text NOT NULL,
                    "Name" text NOT NULL,
                    "Value" text NOT NULL
                )
                """);
        }
        await db.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_TextOverrides_OrganizationId_Culture_Name"
            ON "TextOverrides" ("OrganizationId", "Culture", "Name")
            """);
    }

    private async Task EnsurePackageInstalls()
    {
        if (IsSqlite)
        {
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "PackageInstalls" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_PackageInstalls" PRIMARY KEY,
                    "InstalledAt" TEXT NOT NULL
                )
                """);
            return;
        }
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "PackageInstalls" (
                "Id" text NOT NULL PRIMARY KEY,
                "InstalledAt" timestamp with time zone NOT NULL
            )
            """);
    }

    private async Task EnsureSkinColumns()
    {
        var names = await ColumnNames("Designs");
        if (!Contains(names, "Radius"))
        {
            if (IsSqlite)
            {
                await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Designs" ADD COLUMN "Radius" TEXT NOT NULL DEFAULT '0.5rem'""");
            }
            else
            {
                await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Designs" ADD COLUMN "Radius" text NOT NULL DEFAULT '0.5rem'""");
            }
        }
        if (!Contains(names, "Space"))
        {
            if (IsSqlite)
            {
                await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Designs" ADD COLUMN "Space" TEXT NOT NULL DEFAULT '0.25rem'""");
            }
            else
            {
                await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Designs" ADD COLUMN "Space" text NOT NULL DEFAULT '0.25rem'""");
            }
        }
    }

    private async Task EnsureFieldColumns()
    {
        var names = await ColumnNames("AttributeDefinitions");
        if (!Contains(names, "InputKind"))
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "AttributeDefinitions" ADD COLUMN "InputKind" TEXT NOT NULL DEFAULT ''""");
        }
        if (!Contains(names, "ViewKind"))
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "AttributeDefinitions" ADD COLUMN "ViewKind" TEXT NOT NULL DEFAULT ''""");
        }
        if (!Contains(names, "GroupName"))
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "AttributeDefinitions" ADD COLUMN "GroupName" TEXT NOT NULL DEFAULT ''""");
        }
    }

    private async Task EnsureArchiveColumns()
    {
        await EnsureArchivedAt("CustomerAccounts");
        await EnsureArchivedAt("AttributeDefinitions");
        await EnsureArchivedAt("Faqs");
        await EnsureArchivedAt("Designs");
        await EnsureArchivedAt("Tickets");
        await EnsureArchivedAt("Roles");
        await EnsureArchivedAt("Rights");
    }

    private async Task EnsureArchivedAt(string table)
    {
        var names = await ColumnNames(table);
        if (Contains(names, "ArchivedAt"))
        {
            return;
        }
        if (IsSqlite)
        {
            await AddSqliteArchivedAt(table);
            return;
        }
        await AddPostgresArchivedAt(table);
    }

    private async Task AddSqliteArchivedAt(string table)
    {
        if (table == "CustomerAccounts")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "CustomerAccounts" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
        else if (table == "AttributeDefinitions")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "AttributeDefinitions" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
        else if (table == "Faqs")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Faqs" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
        else if (table == "Designs")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Designs" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
        else if (table == "Tickets")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
        else if (table == "Roles")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Roles" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
        else if (table == "Rights")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Rights" ADD COLUMN "ArchivedAt" TEXT NULL""");
        }
    }

    private async Task AddPostgresArchivedAt(string table)
    {
        if (table == "CustomerAccounts")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "CustomerAccounts" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
        else if (table == "AttributeDefinitions")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "AttributeDefinitions" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
        else if (table == "Faqs")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Faqs" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
        else if (table == "Designs")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Designs" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
        else if (table == "Tickets")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
        else if (table == "Roles")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Roles" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
        else if (table == "Rights")
        {
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Rights" ADD COLUMN "ArchivedAt" timestamp with time zone NULL""");
        }
    }

    private async Task<List<string>> ColumnNames(string table)
    {
        var names = new List<string>();
        var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync();
        }
        await using var command = connection.CreateCommand();
        command.CommandText = IsSqlite
            ? $"SELECT name FROM pragma_table_info('{table}')"
            : $"SELECT column_name FROM information_schema.columns WHERE table_name = '{table}'";
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(0));
        }
        return names;
    }

    private async Task<List<AttributeDefinitionRow>> Definitions(Guid orgId)
    {
        await EnsureDefinitions(orgId);
        return await db.AttributeDefinitions.Where(row => row.OrganizationId == orgId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
    }

    private async Task<DesignRow> OwnedDesign(Actor actor, string id)
    {
        var row = await db.Designs.FirstOrDefaultAsync(item => item.Id == id && item.ArchivedAt == null);
        if (row is null || row.IsBuiltIn || row.OwnerUserId != actor.Id)
        {
            throw new OtaiDeskRejectedException($"Unknown skin: {id}");
        }
        return row;
    }

    private async Task<AttributeDefinitionRow> LiveDefinition(Actor actor, Guid id)
    {
        var row = await db.AttributeDefinitions.FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == actor.OrganizationId && item.ArchivedAt == null);
        return row ?? throw new OtaiDeskRejectedException("Attribute not found");
    }

    private async Task<UserRow> LiveUser(Actor actor, Guid id)
    {
        var row = await db.Users.Include(item => item.Roles).FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == actor.OrganizationId && item.IsActive);
        return row ?? throw new OtaiDeskRejectedException("User not found");
    }

    private async Task<CustomerAccountRow> LiveAccount(Actor actor, Guid id)
    {
        var row = await db.CustomerAccounts.FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == actor.OrganizationId && item.ArchivedAt == null);
        return row ?? throw new OtaiDeskRejectedException("Organization not found");
    }

    private async Task<FaqRow> LiveFaq(Actor actor, Guid id)
    {
        var row = await db.Faqs.FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == actor.OrganizationId && item.ArchivedAt == null);
        return row ?? throw new OtaiDeskRejectedException("Answer not found");
    }

    private async Task<RoleRow> Role(string name)
    {
        var role = await db.Roles.Include(row => row.Rights).FirstOrDefaultAsync(row => row.Name == name && row.ArchivedAt == null);
        return role ?? throw new OtaiDeskRejectedException($"Unknown role: {name}");
    }

    private static Actor ToActor(UserRow user)
    {
        var rights = user.Roles.SelectMany(role => role.Rights).Select(right => right.Name).ToHashSet();
        return new Actor(user.Id, user.OrganizationId, user.Email, user.DisplayName, rights, user.DesignId);
    }

    private static void RequireRight(Actor actor, string right, string message)
    {
        if (!actor.Rights.Contains(right))
        {
            throw new OtaiDeskRejectedException(message);
        }
    }

    private static (string FirstName, string LastName) SplitName(string displayName)
    {
        var trimmed = displayName.Trim();
        var space = trimmed.IndexOf(' ');
        if (space < 0)
        {
            return (trimmed, "");
        }
        return (trimmed[..space], trimmed[(space + 1)..].Trim());
    }

    private static string JoinedName(string firstName, string lastName)
    {
        return string.Join(' ', new[] { firstName, lastName }.Where(part => part.Length > 0));
    }

    private static string EmailOf(string raw)
    {
        var value = Required(raw, "email");
        if (value.Contains(' ') || !value.Contains('@'))
        {
            throw new OtaiDeskRejectedException($"Invalid email: {value}");
        }
        return value;
    }

    private static string Required(string raw, string field)
    {
        var value = raw.Trim();
        if (value.Length == 0)
        {
            throw new OtaiDeskRejectedException($"{field} is required");
        }
        return value;
    }

    private static string? BlankToNull(string? raw)
    {
        var value = raw?.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static string[] SplitOptions(string? raw)
    {
        return (raw ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    private static string? OptionsJsonFor(string kind, string? options)
    {
        string[]? parsed = kind == "select" ? SplitOptions(options) : null;
        if (kind == "select" && (parsed is null || parsed.Length == 0))
        {
            throw new OtaiDeskRejectedException("select needs options");
        }
        if (kind != "select" && !string.IsNullOrWhiteSpace(options))
        {
            throw new OtaiDeskRejectedException("options are only for select");
        }
        return parsed is null ? null : JsonSerializer.Serialize(parsed);
    }

    private bool IsSqlite => db.Database.ProviderName?.Contains("Sqlite", StringComparison.Ordinal) == true;

    private static bool Contains(List<string> names, string column)
    {
        return names.Exists(name => string.Equals(name, column, StringComparison.OrdinalIgnoreCase));
    }
}
