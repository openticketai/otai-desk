var hr=Object.defineProperty;var mr=Object.getOwnPropertyDescriptor;var n=(o,t,e,r)=>{for(var i=r>1?void 0:r?mr(t,e):t,s=o.length-1,d;s>=0;s--)(d=o[s])&&(i=(r?d(t,e,i):d(i))||i);return r&&i&&hr(t,e,i),i};var Le=globalThis,Re=Le.ShadowRoot&&(Le.ShadyCSS===void 0||Le.ShadyCSS.nativeShadow)&&"adoptedStyleSheets"in Document.prototype&&"replace"in CSSStyleSheet.prototype,qe=Symbol(),at=new WeakMap,ge=class{constructor(t,e,r){if(this._$cssResult$=!0,r!==qe)throw Error("CSSResult is not constructable. Use `unsafeCSS` or `css` instead.");this.cssText=t,this.t=e}get styleSheet(){let t=this.o,e=this.t;if(Re&&t===void 0){let r=e!==void 0&&e.length===1;r&&(t=at.get(e)),t===void 0&&((this.o=t=new CSSStyleSheet).replaceSync(this.cssText),r&&at.set(e,t))}return t}toString(){return this.cssText}},h=o=>new ge(typeof o=="string"?o:o+"",void 0,qe),m=(o,...t)=>{let e=o.length===1?o[0]:t.reduce((r,i,s)=>r+(d=>{if(d._$cssResult$===!0)return d.cssText;if(typeof d=="number")return d;throw Error("Value passed to 'css' function must be a 'css' function result: "+d+". Use 'unsafeCSS' to pass non-literal values, but take care to ensure page security.")})(i)+o[s+1],o[0]);return new ge(e,o,qe)},lt=(o,t)=>{if(Re)o.adoptedStyleSheets=t.map(e=>e instanceof CSSStyleSheet?e:e.styleSheet);else for(let e of t){let r=document.createElement("style"),i=Le.litNonce;i!==void 0&&r.setAttribute("nonce",i),r.textContent=e.cssText,o.appendChild(r)}},We=Re?o=>o:o=>o instanceof CSSStyleSheet?(t=>{let e="";for(let r of t.cssRules)e+=r.cssText;return h(e)})(o):o;var{is:fr,defineProperty:vr,getOwnPropertyDescriptor:br,getOwnPropertyNames:gr,getOwnPropertySymbols:yr,getPrototypeOf:xr}=Object,_e=globalThis,dt=_e.trustedTypes,wr=dt?dt.emptyScript:"",Sr=_e.reactiveElementPolyfillSupport,ye=(o,t)=>o,xe={toAttribute(o,t){switch(t){case Boolean:o=o?wr:null;break;case Object:case Array:o=o==null?o:JSON.stringify(o)}return o},fromAttribute(o,t){let e=o;switch(t){case Boolean:e=o!==null;break;case Number:e=o===null?null:Number(o);break;case Object:case Array:try{e=JSON.parse(o)}catch{e=null}}return e}},Ie=(o,t)=>!fr(o,t),ct={attribute:!0,type:String,converter:xe,reflect:!1,useDefault:!1,hasChanged:Ie};Symbol.metadata??=Symbol("metadata"),_e.litPropertyMetadata??=new WeakMap;var ee=class extends HTMLElement{static addInitializer(t){this._$Ei(),(this.l??=[]).push(t)}static get observedAttributes(){return this.finalize(),this._$Eh&&[...this._$Eh.keys()]}static createProperty(t,e=ct){if(e.state&&(e.attribute=!1),this._$Ei(),this.prototype.hasOwnProperty(t)&&((e=Object.create(e)).wrapped=!0),this.elementProperties.set(t,e),!e.noAccessor){let r=Symbol(),i=this.getPropertyDescriptor(t,r,e);i!==void 0&&vr(this.prototype,t,i)}}static getPropertyDescriptor(t,e,r){let{get:i,set:s}=br(this.prototype,t)??{get(){return this[e]},set(d){this[e]=d}};return{get:i,set(d){let g=i?.call(this);s?.call(this,d),this.requestUpdate(t,g,r)},configurable:!0,enumerable:!0}}static getPropertyOptions(t){return this.elementProperties.get(t)??ct}static _$Ei(){if(this.hasOwnProperty(ye("elementProperties")))return;let t=xr(this);t.finalize(),t.l!==void 0&&(this.l=[...t.l]),this.elementProperties=new Map(t.elementProperties)}static finalize(){if(this.hasOwnProperty(ye("finalized")))return;if(this.finalized=!0,this._$Ei(),this.hasOwnProperty(ye("properties"))){let e=this.properties,r=[...gr(e),...yr(e)];for(let i of r)this.createProperty(i,e[i])}let t=this[Symbol.metadata];if(t!==null){let e=litPropertyMetadata.get(t);if(e!==void 0)for(let[r,i]of e)this.elementProperties.set(r,i)}this._$Eh=new Map;for(let[e,r]of this.elementProperties){let i=this._$Eu(e,r);i!==void 0&&this._$Eh.set(i,e)}this.elementStyles=this.finalizeStyles(this.styles)}static finalizeStyles(t){let e=[];if(Array.isArray(t)){let r=new Set(t.flat(1/0).reverse());for(let i of r)e.unshift(We(i))}else t!==void 0&&e.push(We(t));return e}static _$Eu(t,e){let r=e.attribute;return r===!1?void 0:typeof r=="string"?r:typeof t=="string"?t.toLowerCase():void 0}constructor(){super(),this._$Ep=void 0,this.isUpdatePending=!1,this.hasUpdated=!1,this._$Em=null,this._$Ev()}_$Ev(){this._$ES=new Promise(t=>this.enableUpdating=t),this._$AL=new Map,this._$E_(),this.requestUpdate(),this.constructor.l?.forEach(t=>t(this))}addController(t){(this._$EO??=new Set).add(t),this.renderRoot!==void 0&&this.isConnected&&t.hostConnected?.()}removeController(t){this._$EO?.delete(t)}_$E_(){let t=new Map,e=this.constructor.elementProperties;for(let r of e.keys())this.hasOwnProperty(r)&&(t.set(r,this[r]),delete this[r]);t.size>0&&(this._$Ep=t)}createRenderRoot(){let t=this.shadowRoot??this.attachShadow(this.constructor.shadowRootOptions);return lt(t,this.constructor.elementStyles),t}connectedCallback(){this.renderRoot??=this.createRenderRoot(),this.enableUpdating(!0),this._$EO?.forEach(t=>t.hostConnected?.())}enableUpdating(t){}disconnectedCallback(){this._$EO?.forEach(t=>t.hostDisconnected?.())}attributeChangedCallback(t,e,r){this._$AK(t,r)}_$ET(t,e){let r=this.constructor.elementProperties.get(t),i=this.constructor._$Eu(t,r);if(i!==void 0&&r.reflect===!0){let s=(r.converter?.toAttribute!==void 0?r.converter:xe).toAttribute(e,r.type);this._$Em=t,s==null?this.removeAttribute(i):this.setAttribute(i,s),this._$Em=null}}_$AK(t,e){let r=this.constructor,i=r._$Eh.get(t);if(i!==void 0&&this._$Em!==i){let s=r.getPropertyOptions(i),d=typeof s.converter=="function"?{fromAttribute:s.converter}:s.converter?.fromAttribute!==void 0?s.converter:xe;this._$Em=i;let g=d.fromAttribute(e,s.type);this[i]=g??this._$Ej?.get(i)??g,this._$Em=null}}requestUpdate(t,e,r,i=!1,s){if(t!==void 0){let d=this.constructor;if(i===!1&&(s=this[t]),r??=d.getPropertyOptions(t),!((r.hasChanged??Ie)(s,e)||r.useDefault&&r.reflect&&s===this._$Ej?.get(t)&&!this.hasAttribute(d._$Eu(t,r))))return;this.C(t,e,r)}this.isUpdatePending===!1&&(this._$ES=this._$EP())}C(t,e,{useDefault:r,reflect:i,wrapped:s},d){r&&!(this._$Ej??=new Map).has(t)&&(this._$Ej.set(t,d??e??this[t]),s!==!0||d!==void 0)||(this._$AL.has(t)||(this.hasUpdated||r||(e=void 0),this._$AL.set(t,e)),i===!0&&this._$Em!==t&&(this._$Eq??=new Set).add(t))}async _$EP(){this.isUpdatePending=!0;try{await this._$ES}catch(e){Promise.reject(e)}let t=this.scheduleUpdate();return t!=null&&await t,!this.isUpdatePending}scheduleUpdate(){return this.performUpdate()}performUpdate(){if(!this.isUpdatePending)return;if(!this.hasUpdated){if(this.renderRoot??=this.createRenderRoot(),this._$Ep){for(let[i,s]of this._$Ep)this[i]=s;this._$Ep=void 0}let r=this.constructor.elementProperties;if(r.size>0)for(let[i,s]of r){let{wrapped:d}=s,g=this[i];d!==!0||this._$AL.has(i)||g===void 0||this.C(i,void 0,s,g)}}let t=!1,e=this._$AL;try{t=this.shouldUpdate(e),t?(this.willUpdate(e),this._$EO?.forEach(r=>r.hostUpdate?.()),this.update(e)):this._$EM()}catch(r){throw t=!1,this._$EM(),r}t&&this._$AE(e)}willUpdate(t){}_$AE(t){this._$EO?.forEach(e=>e.hostUpdated?.()),this.hasUpdated||(this.hasUpdated=!0,this.firstUpdated(t)),this.updated(t)}_$EM(){this._$AL=new Map,this.isUpdatePending=!1}get updateComplete(){return this.getUpdateComplete()}getUpdateComplete(){return this._$ES}shouldUpdate(t){return!0}update(t){this._$Eq&&=this._$Eq.forEach(e=>this._$ET(e,this[e])),this._$EM()}updated(t){}firstUpdated(t){}};ee.elementStyles=[],ee.shadowRootOptions={mode:"open"},ee[ye("elementProperties")]=new Map,ee[ye("finalized")]=new Map,Sr?.({ReactiveElement:ee}),(_e.reactiveElementVersions??=[]).push("2.1.2");var Ye=globalThis,ut=o=>o,Me=Ye.trustedTypes,pt=Me?Me.createPolicy("lit-html",{createHTML:o=>o}):void 0,gt="$lit$",ne=`lit$${Math.random().toFixed(9).slice(2)}$`,yt="?"+ne,$r=`<${yt}>`,ue=document,Se=()=>ue.createComment(""),$e=o=>o===null||typeof o!="object"&&typeof o!="function",Qe=Array.isArray,kr=o=>Qe(o)||typeof o?.[Symbol.iterator]=="function",Oe=`[ 	
\f\r]`,we=/<(?:(!--|\/[^a-zA-Z])|(\/?[a-zA-Z][^>\s]*)|(\/?$))/g,ht=/-->/g,mt=/>/g,de=RegExp(`>|${Oe}(?:([^\\s"'>=/]+)(${Oe}*=${Oe}*(?:[^ 	
\f\r"'\`<>=]|("|')|))|$)`,"g"),ft=/'/g,vt=/"/g,xt=/^(?:script|style|textarea|title)$/i,Je=o=>(t,...e)=>({_$litType$:o,strings:t,values:e}),c=Je(1),zi=Je(2),Pi=Je(3),te=Symbol.for("lit-noChange"),p=Symbol.for("lit-nothing"),bt=new WeakMap,ce=ue.createTreeWalker(ue,129);function wt(o,t){if(!Qe(o)||!o.hasOwnProperty("raw"))throw Error("invalid template strings array");return pt!==void 0?pt.createHTML(t):t}var Er=(o,t)=>{let e=o.length-1,r=[],i,s=t===2?"<svg>":t===3?"<math>":"",d=we;for(let g=0;g<e;g++){let y=o[g],E,L,$=-1,X=0;for(;X<y.length&&(d.lastIndex=X,L=d.exec(y),L!==null);)X=d.lastIndex,d===we?L[1]==="!--"?d=ht:L[1]!==void 0?d=mt:L[2]!==void 0?(xt.test(L[2])&&(i=RegExp("</"+L[2],"g")),d=de):L[3]!==void 0&&(d=de):d===de?L[0]===">"?(d=i??we,$=-1):L[1]===void 0?$=-2:($=d.lastIndex-L[2].length,E=L[1],d=L[3]===void 0?de:L[3]==='"'?vt:ft):d===vt||d===ft?d=de:d===ht||d===mt?d=we:(d=de,i=void 0);let ie=d===de&&o[g+1].startsWith("/>")?" ":"";s+=d===we?y+$r:$>=0?(r.push(E),y.slice(0,$)+gt+y.slice($)+ne+ie):y+ne+($===-2?g:ie)}return[wt(o,s+(o[e]||"<?>")+(t===2?"</svg>":t===3?"</math>":"")),r]},ke=class o{constructor({strings:t,_$litType$:e},r){let i;this.parts=[];let s=0,d=0,g=t.length-1,y=this.parts,[E,L]=Er(t,e);if(this.el=o.createElement(E,r),ce.currentNode=this.el.content,e===2||e===3){let $=this.el.content.firstChild;$.replaceWith(...$.childNodes)}for(;(i=ce.nextNode())!==null&&y.length<g;){if(i.nodeType===1){if(i.hasAttributes())for(let $ of i.getAttributeNames())if($.endsWith(gt)){let X=L[d++],ie=i.getAttribute($).split(ne),Ae=/([.?@])?(.*)/.exec(X);y.push({type:1,index:s,name:Ae[2],strings:ie,ctor:Ae[1]==="."?je:Ae[1]==="?"?Ge:Ae[1]==="@"?Ke:fe}),i.removeAttribute($)}else $.startsWith(ne)&&(y.push({type:6,index:s}),i.removeAttribute($));if(xt.test(i.tagName)){let $=i.textContent.split(ne),X=$.length-1;if(X>0){i.textContent=Me?Me.emptyScript:"";for(let ie=0;ie<X;ie++)i.append($[ie],Se()),ce.nextNode(),y.push({type:2,index:++s});i.append($[X],Se())}}}else if(i.nodeType===8)if(i.data===yt)y.push({type:2,index:s});else{let $=-1;for(;($=i.data.indexOf(ne,$+1))!==-1;)y.push({type:7,index:s}),$+=ne.length-1}s++}}static createElement(t,e){let r=ue.createElement("template");return r.innerHTML=t,r}};function me(o,t,e=o,r){if(t===te)return t;let i=r!==void 0?e._$Co?.[r]:e._$Cl,s=$e(t)?void 0:t._$litDirective$;return i?.constructor!==s&&(i?._$AO?.(!1),s===void 0?i=void 0:(i=new s(o),i._$AT(o,e,r)),r!==void 0?(e._$Co??=[])[r]=i:e._$Cl=i),i!==void 0&&(t=me(o,i._$AS(o,t.values),i,r)),t}var Fe=class{constructor(t,e){this._$AV=[],this._$AN=void 0,this._$AD=t,this._$AM=e}get parentNode(){return this._$AM.parentNode}get _$AU(){return this._$AM._$AU}u(t){let{el:{content:e},parts:r}=this._$AD,i=(t?.creationScope??ue).importNode(e,!0);ce.currentNode=i;let s=ce.nextNode(),d=0,g=0,y=r[0];for(;y!==void 0;){if(d===y.index){let E;y.type===2?E=new Ee(s,s.nextSibling,this,t):y.type===1?E=new y.ctor(s,y.name,y.strings,this,t):y.type===6&&(E=new Ze(s,this,t)),this._$AV.push(E),y=r[++g]}d!==y?.index&&(s=ce.nextNode(),d++)}return ce.currentNode=ue,i}p(t){let e=0;for(let r of this._$AV)r!==void 0&&(r.strings!==void 0?(r._$AI(t,r,e),e+=r.strings.length-2):r._$AI(t[e])),e++}},Ee=class o{get _$AU(){return this._$AM?._$AU??this._$Cv}constructor(t,e,r,i){this.type=2,this._$AH=p,this._$AN=void 0,this._$AA=t,this._$AB=e,this._$AM=r,this.options=i,this._$Cv=i?.isConnected??!0}get parentNode(){let t=this._$AA.parentNode,e=this._$AM;return e!==void 0&&t?.nodeType===11&&(t=e.parentNode),t}get startNode(){return this._$AA}get endNode(){return this._$AB}_$AI(t,e=this){t=me(this,t,e),$e(t)?t===p||t==null||t===""?(this._$AH!==p&&this._$AR(),this._$AH=p):t!==this._$AH&&t!==te&&this._(t):t._$litType$!==void 0?this.$(t):t.nodeType!==void 0?this.T(t):kr(t)?this.k(t):this._(t)}O(t){return this._$AA.parentNode.insertBefore(t,this._$AB)}T(t){this._$AH!==t&&(this._$AR(),this._$AH=this.O(t))}_(t){this._$AH!==p&&$e(this._$AH)?this._$AA.nextSibling.data=t:this.T(ue.createTextNode(t)),this._$AH=t}$(t){let{values:e,_$litType$:r}=t,i=typeof r=="number"?this._$AC(t):(r.el===void 0&&(r.el=ke.createElement(wt(r.h,r.h[0]),this.options)),r);if(this._$AH?._$AD===i)this._$AH.p(e);else{let s=new Fe(i,this),d=s.u(this.options);s.p(e),this.T(d),this._$AH=s}}_$AC(t){let e=bt.get(t.strings);return e===void 0&&bt.set(t.strings,e=new ke(t)),e}k(t){Qe(this._$AH)||(this._$AH=[],this._$AR());let e=this._$AH,r,i=0;for(let s of t)i===e.length?e.push(r=new o(this.O(Se()),this.O(Se()),this,this.options)):r=e[i],r._$AI(s),i++;i<e.length&&(this._$AR(r&&r._$AB.nextSibling,i),e.length=i)}_$AR(t=this._$AA.nextSibling,e){for(this._$AP?.(!1,!0,e);t!==this._$AB;){let r=ut(t).nextSibling;ut(t).remove(),t=r}}setConnected(t){this._$AM===void 0&&(this._$Cv=t,this._$AP?.(t))}},fe=class{get tagName(){return this.element.tagName}get _$AU(){return this._$AM._$AU}constructor(t,e,r,i,s){this.type=1,this._$AH=p,this._$AN=void 0,this.element=t,this.name=e,this._$AM=i,this.options=s,r.length>2||r[0]!==""||r[1]!==""?(this._$AH=Array(r.length-1).fill(new String),this.strings=r):this._$AH=p}_$AI(t,e=this,r,i){let s=this.strings,d=!1;if(s===void 0)t=me(this,t,e,0),d=!$e(t)||t!==this._$AH&&t!==te,d&&(this._$AH=t);else{let g=t,y,E;for(t=s[0],y=0;y<s.length-1;y++)E=me(this,g[r+y],e,y),E===te&&(E=this._$AH[y]),d||=!$e(E)||E!==this._$AH[y],E===p?t=p:t!==p&&(t+=(E??"")+s[y+1]),this._$AH[y]=E}d&&!i&&this.j(t)}j(t){t===p?this.element.removeAttribute(this.name):this.element.setAttribute(this.name,t??"")}},je=class extends fe{constructor(){super(...arguments),this.type=3}j(t){this.element[this.name]=t===p?void 0:t}},Ge=class extends fe{constructor(){super(...arguments),this.type=4}j(t){this.element.toggleAttribute(this.name,!!t&&t!==p)}},Ke=class extends fe{constructor(t,e,r,i,s){super(t,e,r,i,s),this.type=5}_$AI(t,e=this){if((t=me(this,t,e,0)??p)===te)return;let r=this._$AH,i=t===p&&r!==p||t.capture!==r.capture||t.once!==r.once||t.passive!==r.passive,s=t!==p&&(r===p||i);i&&this.element.removeEventListener(this.name,this,r),s&&this.element.addEventListener(this.name,this,t),this._$AH=t}handleEvent(t){typeof this._$AH=="function"?this._$AH.call(this.options?.host??this.element,t):this._$AH.handleEvent(t)}},Ze=class{constructor(t,e,r){this.element=t,this.type=6,this._$AN=void 0,this._$AM=e,this.options=r}get _$AU(){return this._$AM._$AU}_$AI(t){me(this,t)}};var Tr=Ye.litHtmlPolyfillSupport;Tr?.(ke,Ee),(Ye.litHtmlVersions??=[]).push("3.3.3");var St=(o,t,e)=>{let r=e?.renderBefore??t,i=r._$litPart$;if(i===void 0){let s=e?.renderBefore??null;r._$litPart$=i=new Ee(t.insertBefore(Se(),s),s,void 0,e??{})}return i._$AI(o),i};var Xe=globalThis,u=class extends ee{constructor(){super(...arguments),this.renderOptions={host:this},this._$Do=void 0}createRenderRoot(){let t=super.createRenderRoot();return this.renderOptions.renderBefore??=t.firstChild,t}update(t){let e=this.render();this.hasUpdated||(this.renderOptions.isConnected=this.isConnected),super.update(t),this._$Do=St(e,this.renderRoot,this.renderOptions)}connectedCallback(){super.connectedCallback(),this._$Do?.setConnected(!0)}disconnectedCallback(){super.disconnectedCallback(),this._$Do?.setConnected(!1)}render(){return te}};u._$litElement$=!0,u.finalized=!0,Xe.litElementHydrateSupport?.({LitElement:u});var Cr=Xe.litElementPolyfillSupport;Cr?.({LitElement:u});(Xe.litElementVersions??=[]).push("4.2.2");var f=o=>(t,e)=>{e!==void 0?e.addInitializer(()=>{customElements.define(o,t)}):customElements.define(o,t)};var Ar={attribute:!0,type:String,converter:xe,reflect:!1,hasChanged:Ie},Lr=(o=Ar,t,e)=>{let{kind:r,metadata:i}=e,s=globalThis.litPropertyMetadata.get(i);if(s===void 0&&globalThis.litPropertyMetadata.set(i,s=new Map),r==="setter"&&((o=Object.create(o)).wrapped=!0),s.set(e.name,o),r==="accessor"){let{name:d}=e;return{set(g){let y=t.get.call(this);t.set.call(this,g),this.requestUpdate(d,y,o,!0,g)},init(g){return g!==void 0&&this.C(d,void 0,o,g),g}}}if(r==="setter"){let{name:d}=e;return function(g){let y=this[d];t.call(this,g),this.requestUpdate(d,y,o,!0,g)}}throw Error("Unsupported decorator location: "+r)};function a(o){return(t,e)=>typeof e=="object"?Lr(o,t,e):((r,i,s)=>{let d=i.hasOwnProperty(s);return i.constructor.createProperty(s,r),d?Object.getOwnPropertyDescriptor(i,s):void 0})(o,t,e)}function T(o){return a({...o,state:!0,attribute:!1})}function k(o,t,e,r){if(!(typeof e=="string"&&r.includes(e)))throw new Error(`${o}: ${t} "${String(e)}" is not one of ${r.join(", ")}.`)}var et=["neutral","primary","success","info","warning","error"];function S(o,t){class e extends o{constructor(...s){super(...s);this.color=t.value;t.reflect&&(this.color=t.value)}willUpdate(s){super.willUpdate(s),k(this.localName,"color",this.color,et)}}return n([a({type:String,reflect:!0,useDefault:!0})],e.prototype,"color",2),e}var Rr=["comfortable","compact"],v=`
:host([density="comfortable"]) {
  --otai-density: 1;
}

:host([density="compact"]) {
  --otai-density: 0.625;
}
`;function b(o){class t extends o{constructor(...i){super(...i);this.density=null}willUpdate(i){super.willUpdate(i),this.density!==null&&k(this.localName,"density",this.density,Rr)}}return n([a({type:String,reflect:!0,useDefault:!0})],t.prototype,"density",2),t}var tt=["sm","md","lg"];function w(o,t){class e extends o{constructor(...s){super(...s);this.size=t}willUpdate(s){super.willUpdate(s),k(this.localName,"size",this.size,tt)}}return n([a({type:String,reflect:!0,useDefault:!0})],e.prototype,"size",2),e}var W=["solid","soft","outline"],ze=[...W,"ghost"],$t=["info","warning","error","success"];function I(o,t,e){class r extends o{constructor(...d){super(...d);this.variant=e}willUpdate(d){super.willUpdate(d),k(this.localName,"variant",this.variant,t)}}return n([a({type:String,reflect:!0,useDefault:!0})],r.prototype,"variant",2),r}var C=`
:host,
:host([color="primary"]) {
  --ui-solid: var(--color-primary);
  --ui-solid-hover: var(--color-primary-dark);
  --ui-solid-line: transparent;
  --ui-on: var(--color-white);
  --ui-ink: var(--color-primary);
  --ui-line: var(--color-primary);
  --ui-line-soft: color-mix(in srgb, var(--color-primary) 20%, transparent);
  --ui-tint: color-mix(in srgb, var(--color-primary) 10%, transparent);
  --ui-ring: var(--color-primary);
}

:host([color="neutral"]) {
  --ui-solid: var(--color-surface-lighter);
  --ui-solid-hover: var(--color-surface-dark);
  --ui-solid-line: var(--color-border-dark);
  --ui-on: var(--color-text-1);
  --ui-ink: var(--color-text-1);
  --ui-line: var(--color-border-dark);
  --ui-line-soft: transparent;
  --ui-tint: var(--color-surface-dark);
  --ui-ring: var(--color-border-dark);
}

:host([color="success"]) {
  --ui-solid: var(--color-success);
  --ui-solid-hover: var(--color-success-dark);
  --ui-solid-line: transparent;
  --ui-on: var(--color-white);
  --ui-ink: var(--color-success);
  --ui-line: var(--color-success);
  --ui-line-soft: color-mix(in srgb, var(--color-success) 20%, transparent);
  --ui-tint: color-mix(in srgb, var(--color-success) 10%, transparent);
  --ui-ring: var(--color-success);
}

:host([color="info"]) {
  --ui-solid: var(--color-info);
  --ui-solid-hover: color-mix(in srgb, var(--color-info) 90%, transparent);
  --ui-solid-line: transparent;
  --ui-on: var(--color-white);
  --ui-ink: var(--color-info);
  --ui-line: var(--color-info);
  --ui-line-soft: color-mix(in srgb, var(--color-info) 20%, transparent);
  --ui-tint: color-mix(in srgb, var(--color-info) 10%, transparent);
  --ui-ring: var(--color-info);
}

:host([color="warning"]) {
  --ui-solid: var(--color-warning);
  --ui-solid-hover: var(--color-warning-dark);
  --ui-solid-line: transparent;
  --ui-on: var(--color-white);
  --ui-ink: var(--color-warning-dark);
  --ui-line: var(--color-warning-dark);
  --ui-line-soft: color-mix(in srgb, var(--color-warning) 15%, transparent);
  --ui-tint: color-mix(in srgb, var(--color-warning) 5%, transparent);
  --ui-ring: var(--color-warning-dark);
}

:host([color="error"]) {
  --ui-solid: var(--color-danger);
  --ui-solid-hover: var(--color-danger-dark);
  --ui-solid-line: transparent;
  --ui-on: var(--color-white);
  --ui-ink: var(--color-danger);
  --ui-line: var(--color-danger);
  --ui-line-soft: color-mix(in srgb, var(--color-danger) 20%, transparent);
  --ui-tint: color-mix(in srgb, var(--color-danger) 10%, transparent);
  --ui-ring: var(--color-danger);
}
`;var kt="otai";function x(o){return`${kt}-${o}`}var l={accordion:x("accordion"),accordionItem:x("accordion-item"),alert:x("alert"),badge:x("badge"),breadcrumbs:x("breadcrumbs"),button:x("button"),card:x("card"),cell:x("cell"),checkboxField:x("checkbox-field"),confirmDialog:x("confirm-dialog"),cookieBanner:x("cookie-banner"),copyField:x("copy-field"),input:x("input"),inputList:x("input-list"),link:x("link"),menuOptionButton:x("menu-option-button"),modal:x("modal"),modalTrigger:x("modal-trigger"),navBar:x("nav-bar"),pageLoadError:x("page-load-error"),radioGroup:x("radio-group"),radioGroupOption:x("radio-group-option"),row:x("row"),sectionCard:x("section-card"),segmentedControl:x("segmented-control"),select:x("select"),selectField:x("select-field"),spinner:x("spinner"),table:x("table"),tabs:x("tabs"),textarea:x("textarea"),textInputField:x("text-input-field"),tooltip:x("tooltip"),transitionFade:x("transition-fade"),transitionSlide:x("transition-slide")};var _r=I(w(S(b(u),{value:"primary",reflect:!1}),"md"),W,"solid"),Ir=m`
  :host {
    box-sizing: border-box;
    display: block;
    border-bottom: 1px solid var(--ui-line);
    color: var(--color-text-1);
    font-family: inherit;
  }

  button {
    box-sizing: border-box;
    display: flex;
    width: 100%;
    align-items: center;
    justify-content: space-between;
    gap: calc(0.75rem * var(--otai-density, 1));
    margin: 0;
    padding: calc(0.75rem * var(--otai-density, 1)) 0;
    border: 0;
    background: transparent;
    color: inherit;
    font-family: inherit;
    font-size: 1rem;
    font-weight: 600;
    line-height: 1.25;
    text-align: start;
    cursor: pointer;
  }

  button:hover {
    background: var(--ui-tint);
  }

  button:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--ui-ring);
  }

  .label {
    min-width: 0;
    color: var(--ui-ink);
  }

  .chevron {
    width: 1.25rem;
    height: 1.25rem;
    flex: none;
    color: var(--ui-ink);
    transition: transform 200ms;
  }

  :host([open]) .chevron {
    transform: rotate(180deg);
  }

  .panel {
    display: grid;
    grid-template-rows: 0fr;
    transition: grid-template-rows 200ms ease;
  }

  :host([open]) .panel {
    grid-template-rows: 1fr;
  }

  .panel-inner {
    overflow: hidden;
  }

  .body {
    padding: 0 0 calc(1rem * var(--otai-density, 1));
    color: var(--color-text-dim);
    font-size: 0.875rem;
    font-weight: 400;
    line-height: 1.5;
  }

  :host([variant="soft"]) {
    border-bottom: 0;
    margin-top: calc(0.5rem * var(--otai-density, 1));
  }

  :host([variant="soft"]:first-child) {
    margin-top: 0;
  }

  :host([variant="soft"]) button,
  :host([variant="soft"]) .body {
    padding-inline: calc(0.75rem * var(--otai-density, 1));
  }

  :host([variant="soft"]) button {
    border-radius: 0.5rem;
    background: var(--ui-tint);
  }

  :host([variant="outline"]) {
    border: 1px solid var(--ui-line);
    border-radius: 0.5rem;
    margin-top: calc(0.75rem * var(--otai-density, 1));
  }

  :host([variant="outline"]:first-child) {
    margin-top: 0;
  }

  :host([variant="outline"]) button,
  :host([variant="outline"]) .body {
    padding-inline: calc(1rem * var(--otai-density, 1));
  }

  :host([size="sm"]) button {
    padding-block: calc(0.5rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) button {
    padding-block: calc(1rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([disabled]) button,
  button:disabled {
    cursor: not-allowed;
    opacity: 0.5;
  }

  @media (prefers-reduced-motion: reduce) {
    .panel,
    .chevron {
      transition: none;
    }
  }
`,Et=0;function Tt(o){return Et+=1,`${o}-${String(Et)}`}var P=class extends _r{constructor(){super(...arguments);this.label=null;this.value=null;this.open=!1;this.disabled=!1;this.triggerId=Tt(`${l.accordion}-trigger`);this.panelId=Tt(`${l.accordion}-panel`);this.onTriggerClick=()=>{if(this.blocked())return;let e=this.group();if(e===null){this.open=!this.open,this.emitToggle();return}e.toggleItem(this)};this.onTriggerKeydown=e=>{this.group()?.moveFocus(this,e)}}connectedCallback(){super.connectedCallback(),this.group()?.requestUpdate()}willUpdate(e){this.inheritGroup(),super.willUpdate(e),this.header()}updated(e){if(super.updated(e),!e.has("open")||typeof e.get("open")!="boolean")return;let r=this.group();r!==null&&queueMicrotask(()=>{r.constrainOpen(this)})}render(){return c`<button
        id=${this.triggerId}
        type="button"
        aria-expanded=${this.open?"true":"false"}
        aria-controls=${this.panelId}
        ?disabled=${this.blocked()}
        @click=${this.onTriggerClick}
        @keydown=${this.onTriggerKeydown}
      >
        <span class="label">${this.header()}</span>
        <svg class="chevron" viewBox="0 0 24 24" aria-hidden="true">
          <path
            fill="none"
            stroke="currentColor"
            stroke-linecap="round"
            stroke-linejoin="round"
            stroke-width="2"
            d="M19 9l-7 7-7-7"
          ></path>
        </svg>
      </button>
      <div
        id=${this.panelId}
        class="panel"
        role="region"
        aria-labelledby=${this.triggerId}
        aria-hidden=${this.open?p:"true"}
        ?inert=${!this.open}
      >
        <div class="panel-inner">
          <div class="body"><slot></slot></div>
        </div>
      </div>`}itemValue(){let e=Ct(this.value);return e!==null?e:this.header()}focusTrigger(){let e=this.renderRoot.querySelector("button");e instanceof HTMLButtonElement&&e.focus()}group(){let e=this.parentElement;return e!==null&&Mr(e)?e:null}inheritGroup(){let e=this.group();e!==null&&(this.color=e.color,this.variant=e.variant,this.size=e.size)}header(){let e=Ct(this.label);if(e===null)throw new Error(`${this.localName}: label is empty.`);return e}blocked(){let e=this.group();return this.disabled||e?.disabled===!0}emitToggle(){this.dispatchEvent(new CustomEvent("toggle",{detail:{value:this.itemValue(),open:this.open},bubbles:!0,composed:!0}))}};P.styles=[h(C),h(v),Ir],P.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,reflect:!0})],P.prototype,"label",2),n([a({type:String,reflect:!0})],P.prototype,"value",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],P.prototype,"open",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],P.prototype,"disabled",2),P=n([f(l.accordionItem)],P);function Mr(o){return o.tagName===l.accordion.toUpperCase()&&typeof o.toggleItem=="function"}function Ct(o){return o===null||o.length===0?null:o}var At=["single","multiple"];var Dr=I(w(S(b(u),{value:"primary",reflect:!1}),"md"),W,"solid"),zr=m`
  :host {
    display: block;
    width: 100%;
  }
`,re=class extends Dr{constructor(){super(...arguments);this.type="single";this.collapsible=null;this.disabled=!1;this.applying=!1;this.hostWorkQueued=!1;this.paintQueued=!1}willUpdate(e){super.willUpdate(e),k(this.localName,"type",this.type,At),this.assertCollapsible(),this.assertUnique()}updated(e){super.updated(e);let r=e.has("color")||e.has("variant")||e.has("size")||e.has("disabled");this.queueHostWork(r)}render(){return c`<slot></slot>`}toggleItem(e){if(!(this.disabled||e.disabled||e.parentElement!==this)){if(this.type==="multiple"){e.open=!e.open,this.emitToggle(e);return}if(e.open){if(!this.isCollapsible())return;e.open=!1,this.emitToggle(e);return}for(let r of this.directItems())r.open=r===e;this.emitToggle(e)}}constrainOpen(e){if(!(this.applying||this.type==="multiple")){this.applying=!0;try{this.keepOneOpen(e)}finally{this.applying=!1}}}moveFocus(e,r){let i=this.focusableItems(),s=i.indexOf(e);if(s===-1)return;let d=Pr(s,i.length,r.key);if(d===null)return;r.preventDefault();let g=i.at(d);g!==void 0&&g.focusTrigger()}keepOneOpen(e){let r=this.directItems(),i=r.filter(d=>d.open),s=e?.open===!0?e:i.at(0);if(s===void 0){!this.isCollapsible()&&e!==void 0&&(e.open=!0);return}for(let d of r)d.open=d===s}queueHostWork(e){this.paintQueued=this.paintQueued||e,!this.hostWorkQueued&&(this.hostWorkQueued=!0,queueMicrotask(()=>{let r=this.paintQueued;this.hostWorkQueued=!1,this.paintQueued=!1,r&&this.paintItems(),this.constrainOpen()}))}paintItems(){for(let e of this.directItems())e.requestUpdate()}focusableItems(){return this.disabled?[]:this.directItems().filter(e=>!e.disabled)}directItems(){return[...this.children].filter(e=>e instanceof P)}assertCollapsible(){let e=this.collapsible;if(!(e===null||e.length===0||e==="true"||e==="false"))throw new Error(`${this.localName}: collapsible "${e}" is not true or false.`)}isCollapsible(){return this.collapsible!=="false"}assertUnique(){let e=new Set;for(let r of this.directItems()){let i=r.itemValue();if(e.has(i))throw new Error(`${this.localName}: value "${i}" is used more than once.`);e.add(i)}}emitToggle(e){let r={value:e.itemValue(),open:e.open};this.dispatchEvent(new CustomEvent("toggle",{detail:r,bubbles:!0,composed:!0}))}};re.styles=[h(C),h(v),zr],n([a({type:String,reflect:!0,useDefault:!0})],re.prototype,"type",2),n([a({reflect:!0})],re.prototype,"collapsible",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],re.prototype,"disabled",2),re=n([f(l.accordion)],re);function Pr(o,t,e){return e==="ArrowDown"?(o+1)%t:e==="ArrowUp"?(o-1+t)%t:e==="Home"?0:e==="End"?t-1:null}var Hr=I(S(b(u),{value:"primary",reflect:!1}),W,"solid"),rt="m11.25 11.25.041-.02a.75.75 0 0 1 1.063.852l-.708 2.836a.75.75 0 0 0 1.063.853l.041-.021M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Zm-9-3.75h.008v.008H12V8.25Z",Nr="M9 12.75 11.25 15 15 9.75M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z",Vr="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126ZM12 15.75h.007v.008H12v-.008Z",Ur="m9.75 9.75 4.5 4.5m0-4.5-4.5 4.5M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z",Br={neutral:rt,primary:rt,info:rt,success:Nr,warning:Vr,error:Ur},qr=m`
  :host {
    box-sizing: border-box;
    display: flex;
    align-items: flex-start;
    gap: calc(0.75rem * var(--otai-density, 1));
    padding: calc(1rem * var(--otai-density, 1));
    border-style: solid;
    border-width: 1px;
    border-radius: 0.5rem;
    border-color: var(--ui-solid-line);
    background: var(--ui-solid);
    color: var(--ui-on);
    font-family: inherit;
    font-size: 0.875rem;
    line-height: 1.5;
  }

  :host([variant="soft"]) {
    border-color: var(--ui-line-soft);
    background: var(--ui-tint);
    color: var(--ui-ink);
  }

  :host([variant="outline"]) {
    border-color: var(--ui-line);
    background: transparent;
    color: var(--ui-ink);
  }

  svg {
    display: block;
    flex: none;
    width: 1.5rem;
    height: 1.5rem;
    margin-top: 0.125rem;
    fill: none;
    stroke: currentColor;
    stroke-width: 1.5;
    stroke-linecap: round;
    stroke-linejoin: round;
  }

  div {
    flex: 1;
    min-width: 0;
  }

  p {
    margin: 0 0 calc(0.25rem * var(--otai-density, 1));
    font-size: 1rem;
    font-weight: 600;
    line-height: 1.25;
  }

  footer {
    margin-top: calc(0.75rem * var(--otai-density, 1));
    border-top: 1px solid var(--ui-line-soft);
    padding-top: calc(0.75rem * var(--otai-density, 1));
  }
`,oe=class extends Hr{constructor(){super(...arguments);this.title="";this.description=null;this.hideIcon=!1;this.footerObserver=null}connectedCallback(){super.connectedCallback(),this.hasAttribute("role")||this.setAttribute("role","alert"),this.footerObserver??=new MutationObserver(()=>{this.requestUpdate()}),this.footerObserver.observe(this,{childList:!0})}disconnectedCallback(){this.footerObserver?.disconnect(),super.disconnectedCallback()}render(){let e=Lt(this.title);return c`${this.hideIcon?p:this.renderIcon()}
      <div>
        ${e===null?p:c`<p>${e}</p>`}
        <slot>${Lt(this.description)??p}</slot>
        <footer ?hidden=${!this.hasFooter()}>
          <slot name="footer"></slot>
        </footer>
      </div>`}renderIcon(){return c`<svg viewBox="0 0 24 24" aria-hidden="true">
      <path d=${Br[this.color]}></path>
    </svg>`}hasFooter(){return[...this.children].some(e=>e.slot==="footer")}};oe.styles=[h(C),h(v),qr],n([a({type:String})],oe.prototype,"title",2),n([a({type:String})],oe.prototype,"description",2),n([a({type:Boolean,reflect:!0,useDefault:!0,attribute:"hide-icon"})],oe.prototype,"hideIcon",2),oe=n([f(l.alert)],oe);function Lt(o){return o===null||o.length===0?null:o}var Wr=I(w(S(b(u),{value:"primary",reflect:!1}),"md"),W,"solid"),Or=m`
  :host {
    display: inline-block;
    vertical-align: middle;
  }

  span {
    box-sizing: border-box;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: calc(0.375rem * var(--otai-density, 1));
    margin: 0;
    padding: calc(0.25rem * var(--otai-density, 1))
      calc(0.625rem * var(--otai-density, 1));
    border-style: solid;
    border-width: 1px;
    border-radius: 0.5rem;
    border-color: var(--ui-solid-line);
    background: var(--ui-solid);
    color: var(--ui-on);
    font-family: inherit;
    font-size: 0.875rem;
    font-weight: 500;
    line-height: 1.25;
    white-space: nowrap;
    transition:
      background-color 200ms,
      border-color 200ms,
      color 200ms;
  }

  :host([variant="soft"]) span {
    border-color: var(--ui-line-soft);
    background: var(--ui-tint);
    color: var(--ui-ink);
  }

  :host([variant="outline"]) span {
    border-color: var(--ui-line);
    background: transparent;
    color: var(--ui-ink);
  }

  :host([size="sm"]) span {
    gap: calc(0.25rem * var(--otai-density, 1));
    padding: calc(0.125rem * var(--otai-density, 1))
      calc(0.5rem * var(--otai-density, 1));
    border-radius: 0.375rem;
    font-size: 0.75rem;
  }

  :host([size="lg"]) span {
    gap: calc(0.5rem * var(--otai-density, 1));
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    border-radius: var(--radius-xl, 1rem);
    font-size: 1rem;
  }
`,ve=class extends Wr{render(){return c`<span><slot></slot></span>`}};ve.styles=[h(C),h(v),Or],ve=n([f(l.badge)],ve);var Rt=["text","email","password","number","date","time","datetime-local","url","tel","search"],_t=["button","submit","reset"];function G(o){return o.attachInternals()}function O(o,t){o.setFormValue(t)}function be(o,t,e,r){if(e&&r){o.setValidity({valueMissing:!0},"required",t);return}o.setValidity({})}function It(o,t){if(Rt.includes(t))return t;throw new Error(`${o}: type "${t}" is not one of ${Rt.join(", ")}.`)}function Mt(o,t){if(_t.includes(t))return t;throw new Error(`${o}: type "${t}" is not one of ${_t.join(", ")}.`)}var Fr=I(w(S(b(u),{value:"primary",reflect:!1}),"md"),ze,"solid"),jr=m`
  :host {
    display: inline-block;
    vertical-align: middle;
  }

  :host([block]) {
    display: block;
    width: 100%;
  }

  button,
  a {
    box-sizing: border-box;
    display: inline-flex;
    width: 100%;
    align-items: center;
    justify-content: center;
    gap: calc(0.5rem * var(--otai-density, 1));
    margin: 0;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
    border-style: solid;
    border-width: 1px;
    border-radius: var(--radius-xl, 1rem);
    border-color: var(--ui-solid-line);
    background: var(--ui-solid);
    color: var(--ui-on);
    font-family: inherit;
    font-size: 1rem;
    font-weight: 500;
    line-height: 1.25;
    text-decoration: none;
    cursor: pointer;
    transition:
      background-color 200ms,
      border-color 200ms,
      color 200ms,
      transform 200ms;
  }

  button:hover,
  a:hover {
    background: var(--ui-solid-hover);
  }

  button:active,
  a:active {
    transform: scale(0.98);
  }

  button:focus-visible,
  a:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--ui-ring);
  }

  :host([variant="soft"]) button,
  :host([variant="soft"]) a {
    border-color: var(--ui-line-soft);
    background: var(--ui-tint);
    color: var(--ui-ink);
  }

  :host([variant="soft"]) button:hover,
  :host([variant="soft"]) a:hover {
    background: var(--ui-tint);
  }

  :host([variant="outline"]) button,
  :host([variant="outline"]) a {
    border-color: var(--ui-line);
    background: transparent;
    color: var(--ui-ink);
  }

  :host([variant="outline"]) button:hover,
  :host([variant="outline"]) a:hover,
  :host([variant="ghost"]) button:hover,
  :host([variant="ghost"]) a:hover {
    background: var(--ui-tint);
  }

  :host([variant="ghost"]) button,
  :host([variant="ghost"]) a {
    border-color: transparent;
    background: transparent;
    color: var(--ui-ink);
  }

  :host([size="sm"]) button,
  :host([size="sm"]) a {
    gap: calc(0.375rem * var(--otai-density, 1));
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) button,
  :host([size="lg"]) a {
    gap: calc(0.625rem * var(--otai-density, 1));
    padding: calc(0.75rem * var(--otai-density, 1))
      calc(1.5rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([disabled]) button,
  :host([disabled]) a,
  :host([loading]) button,
  :host([loading]) a {
    cursor: not-allowed;
    opacity: 0.5;
  }

  :host([loading]) button,
  :host([loading]) a {
    cursor: wait;
  }

  :host([disabled]) button:active,
  :host([disabled]) a:active,
  :host([loading]) button:active,
  :host([loading]) a:active {
    transform: none;
  }
`,A=class extends Fr{constructor(){super();this.disabled=!1;this.loading=!1;this.block=!1;this.href=null;this.to=null;this.type="button";this.name="";this.value="";this.onLinkClick=e=>{this.inactive()&&(e.preventDefault(),e.stopPropagation())};this.onButtonClick=()=>{if(this.inactive())return;let e=this.internals.form;if(e!==null){if(this.type==="submit"){this.name.length>0&&O(this.internals,this.value),e.requestSubmit();return}this.type==="reset"&&e.reset()}};this.internals=G(this)}willUpdate(e){super.willUpdate(e),Mt(this.localName,this.type)}updated(e){super.updated(e),O(this.internals,null)}render(){let e=this.destination();return e===null?this.renderButton():this.renderLink(e)}destination(){let e=Dt(this.to);return e!==null?e:Dt(this.href)}inactive(){return this.disabled||this.loading}renderButton(){let e=this.inactive();return c`<button
      type="button"
      ?disabled=${e}
      aria-busy=${this.loading?"true":p}
      @click=${this.onButtonClick}
    >
      <slot></slot>
    </button>`}renderLink(e){let r=this.inactive();return c`<a
      href=${r?p:e}
      aria-disabled=${r?"true":p}
      aria-busy=${this.loading?"true":p}
      tabindex=${r?"-1":p}
      @click=${this.onLinkClick}
    >
      <slot></slot>
    </a>`}};A.styles=[h(C),h(v),jr],A.formAssociated=!0,A.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:Boolean,reflect:!0,useDefault:!0})],A.prototype,"disabled",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],A.prototype,"loading",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],A.prototype,"block",2),n([a({type:String})],A.prototype,"href",2),n([a({type:String})],A.prototype,"to",2),n([a({type:String,reflect:!0,useDefault:!0})],A.prototype,"type",2),n([a({type:String,reflect:!0})],A.prototype,"name",2),n([a({type:String,reflect:!0})],A.prototype,"value",2),A=n([f(l.button)],A);function Dt(o){return o===null||o.length===0?null:o}var Gr=["none","sm","md","lg"];function Pe(o,t){class e extends o{constructor(...s){super(...s);this.elevation=t}willUpdate(s){super.willUpdate(s),k(this.localName,"elevation",this.elevation,Gr)}}return n([a({type:String,reflect:!0,useDefault:!0})],e.prototype,"elevation",2),e}var Kr=Pe(I(w(S(b(u),{value:"primary",reflect:!1}),"md"),W,"solid"),"none"),Zr=m`
  :host {
    box-sizing: border-box;
    display: block;
    width: 100%;
    padding: calc(1.5rem * var(--otai-density, 1));
    border: 1px solid color-mix(in srgb, var(--ui-line) 50%, transparent);
    border-radius: var(--radius-xl, 1rem);
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 1rem;
    line-height: 1.5;
    transition:
      transform 200ms,
      box-shadow 200ms;
  }

  :host([color="neutral"]) {
    border-color: var(--color-border-dark);
  }

  :host([variant="soft"]) {
    background: var(--color-surface-lighter);
  }

  :host([variant="soft"][color="neutral"]) {
    border-color: color-mix(in srgb, var(--color-border-dark) 80%, transparent);
  }

  :host([variant="outline"]) {
    background: transparent;
  }

  :host([variant="outline"][color="neutral"]) {
    border-color: color-mix(in srgb, var(--color-border-dark) 60%, transparent);
  }

  :host([size="sm"]) {
    padding: calc(1rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) {
    padding: calc(2rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([elevation="sm"]) {
    box-shadow: var(--shadow-sm);
  }

  :host([elevation="md"]) {
    box-shadow: var(--shadow-md);
  }

  :host([elevation="lg"]) {
    box-shadow: var(--shadow-lg);
  }

  :host([hoverable]:hover) {
    transform: translateY(-1px);
    box-shadow: var(--shadow-lg);
  }

  :host([actions-sticky]) {
    height: 100%;
  }

  .column {
    display: flex;
    flex-direction: column;
    height: 100%;
  }

  :host([actions-sticky]) .tail {
    margin-top: auto;
  }

  figure[hidden],
  header[hidden],
  .title[hidden],
  .actions[hidden],
  footer[hidden],
  .tail[hidden] {
    display: none;
  }

  figure {
    margin: calc(-1.5rem * var(--otai-density, 1))
      calc(-1.5rem * var(--otai-density, 1)) 0;
    overflow: hidden;
    border-top-left-radius: inherit;
    border-top-right-radius: inherit;
  }

  :host([size="sm"]) figure {
    margin: calc(-1rem * var(--otai-density, 1))
      calc(-1rem * var(--otai-density, 1)) 0;
  }

  :host([size="lg"]) figure {
    margin: calc(-2rem * var(--otai-density, 1))
      calc(-2rem * var(--otai-density, 1)) 0;
  }

  header {
    margin: 0 0 calc(1rem * var(--otai-density, 1));
  }

  :host([size="sm"]) header {
    margin-bottom: calc(0.5rem * var(--otai-density, 1));
  }

  .title {
    margin: 0 0 calc(0.5rem * var(--otai-density, 1));
    color: var(--color-text-1);
    font-size: 1.125rem;
    font-weight: 700;
    line-height: 1.25;
  }

  :host([size="sm"]) .title {
    margin-bottom: calc(0.25rem * var(--otai-density, 1));
  }

  :host([size="lg"]) .title {
    font-size: 1.25rem;
  }

  .body {
    margin: 0 0 calc(1rem * var(--otai-density, 1));
  }

  :host([size="sm"]) .body {
    margin-bottom: calc(0.5rem * var(--otai-density, 1));
  }

  .actions,
  footer {
    margin-top: calc(1rem * var(--otai-density, 1));
  }

  :host([size="sm"]) .actions,
  :host([size="sm"]) footer {
    margin-top: calc(0.5rem * var(--otai-density, 1));
  }

  footer {
    color: var(--color-text-dim);
  }
`,se=class extends Kr{constructor(){super(...arguments);this.hoverable=!1;this.actionsSticky=!1;this.slotObserver=null}connectedCallback(){super.connectedCallback(),this.slotObserver??=new MutationObserver(()=>{this.requestUpdate()}),this.slotObserver.observe(this,{childList:!0})}disconnectedCallback(){this.slotObserver?.disconnect(),super.disconnectedCallback()}render(){return c`<div class="column">
      <figure ?hidden=${!this.hasSlot("image")}>
        <slot name="image"></slot>
      </figure>
      <header ?hidden=${!this.hasSlot("header")}>
        <slot name="header"></slot>
      </header>
      <div class="title" ?hidden=${!this.hasSlot("title")}>
        <slot name="title"></slot>
      </div>
      <div class="body"><slot></slot></div>
      <div class="tail" ?hidden=${!this.hasTail()}>
        <div class="actions" ?hidden=${!this.hasSlot("actions")}>
          <slot name="actions"></slot>
        </div>
        <footer ?hidden=${!this.hasSlot("footer")}>
          <slot name="footer"></slot>
        </footer>
      </div>
    </div>`}hasTail(){return this.hasSlot("actions")||this.hasSlot("footer")}hasSlot(e){return[...this.children].some(r=>r.slot===e)}};se.styles=[h(C),h(v),Zr],n([a({type:Boolean,reflect:!0,useDefault:!0})],se.prototype,"hoverable",2),n([a({type:Boolean,reflect:!0,useDefault:!0,attribute:"actions-sticky"})],se.prototype,"actionsSticky",2),se=n([f(l.card)],se);var Yr="M4.25 5.5a.75.75 0 0 0-.75.75v8.5c0 .414.336.75.75.75h8.5a.75.75 0 0 0 .75-.75v-4a.75.75 0 0 1 1.5 0v4A2.25 2.25 0 0 1 12.75 17h-8.5A2.25 2.25 0 0 1 2 14.75v-8.5A2.25 2.25 0 0 1 4.25 4h5a.75.75 0 0 1 0 1.5h-5Z",Qr="M6.194 12.753a.75.75 0 0 0 1.06.053L16.5 4.44v2.81a.75.75 0 0 0 1.5 0v-4.5a.75.75 0 0 0-.75-.75h-4.5a.75.75 0 0 0 0 1.5h2.553l-9.056 8.194a.75.75 0 0 0-.053 1.06Z",Jr=m`
  :host {
    display: inline-block;
    vertical-align: middle;
  }

  a {
    box-sizing: border-box;
    font-family: inherit;
    cursor: pointer;
  }

  a:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--ui-ring);
  }

  .text {
    color: var(--color-primary);
    text-decoration: underline;
    transition: color 200ms;
  }

  .text:hover {
    color: var(--color-primary-light);
  }

  .external {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: calc(0.375rem * var(--otai-density, 1));
    margin: 0;
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    border-style: solid;
    border-width: 1px;
    border-radius: var(--radius-xl, 1rem);
    border-color: var(--ui-line);
    background: transparent;
    color: var(--ui-ink);
    font-size: 0.875rem;
    font-weight: 500;
    line-height: 1.25;
    text-decoration: none;
    transition:
      background-color 200ms,
      border-color 200ms,
      color 200ms,
      transform 200ms;
  }

  .external:hover {
    background: var(--ui-tint);
  }

  .external:active {
    transform: scale(0.98);
  }

  :host([icon-only]) .external {
    border-color: transparent;
    padding: calc(0.25rem * var(--otai-density, 1));
  }

  svg {
    width: 1rem;
    height: 1rem;
    flex: none;
    fill: currentColor;
  }
`,F=class extends b(u){constructor(){super(...arguments);this.to="";this.external=!1;this.iconOnly=!1;this.label="";this.destination="";this.accessibleName=""}willUpdate(e){super.willUpdate(e);let r=this.to.trim();if(r.length===0)throw new Error(`${l.link} requires to`);if(this.iconOnly&&!this.external)throw new Error(`${l.link} icon-only requires external`);let i=this.label.trim();if(this.external&&i.length===0)throw new Error(`${l.link} requires label when external is set`);if(this.destination=r,this.accessibleName=i,this.external&&this.iconOnly){this.setAttribute("color","neutral");return}this.removeAttribute("color")}render(){return this.external?c`<a
      class="external"
      href=${this.destination}
      target="_blank"
      rel="noopener noreferrer"
      title=${this.accessibleName}
      aria-label=${this.accessibleName}
    >
      ${Xr()} ${this.iconOnly?p:this.accessibleName}
    </a>`:c`<a class="text" href=${this.destination}><slot></slot></a>`}};F.styles=[h(C),h(v),Jr],F.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String})],F.prototype,"to",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],F.prototype,"external",2),n([a({type:Boolean,reflect:!0,attribute:"icon-only",useDefault:!0})],F.prototype,"iconOnly",2),n([a({type:String})],F.prototype,"label",2),F=n([f(l.link)],F);function Xr(){return c`<svg viewBox="0 0 20 20" aria-hidden="true">
    <path fill-rule="evenodd" clip-rule="evenodd" d=${Yr}></path>
    <path fill-rule="evenodd" clip-rule="evenodd" d=${Qr}></path>
  </svg>`}var eo=w(S(b(u),{value:"neutral",reflect:!0}),"md"),to=m`
  :host {
    display: block;
    color: var(--color-text-1);
    font-family: inherit;
  }

  dialog {
    padding: 0;
    border: none;
    background: transparent;
    color: inherit;
  }

  dialog[open] {
    box-sizing: border-box;
    display: flex;
    width: 100%;
    height: 100%;
    max-width: none;
    max-height: none;
    margin: 0;
    overflow: auto;
  }

  dialog::backdrop {
    background: rgb(0 0 0 / 0.8);
    backdrop-filter: blur(4px);
  }

  .panel {
    box-sizing: border-box;
    width: 100%;
    max-width: 42rem;
    margin: auto;
    overflow: hidden;
    padding: calc(2rem * var(--otai-density, 1));
    border: 1px solid var(--color-border-dark);
    border-radius: var(--radius-2xl, 1.5rem);
    background: var(--color-surface-dark);
    box-shadow:
      0 10px 15px -3px rgb(0 0 0 / 0.35),
      0 4px 6px -4px rgb(0 0 0 / 0.35);
    text-align: left;
    animation: rise 160ms ease;
  }

  :host([size="sm"]) .panel {
    max-width: 28rem;
  }

  :host([size="lg"]) .panel {
    max-width: 56rem;
  }

  :host([color="primary"]) .panel {
    border-color: color-mix(in srgb, var(--color-primary) 50%, transparent);
    background: color-mix(
      in srgb,
      var(--color-primary) 5%,
      var(--color-surface-dark)
    );
  }

  :host([color="success"]) .panel {
    border-color: color-mix(in srgb, var(--color-success) 50%, transparent);
    background: color-mix(
      in srgb,
      var(--color-success) 5%,
      var(--color-surface-dark)
    );
  }

  :host([color="info"]) .panel {
    border-color: color-mix(in srgb, var(--color-info) 50%, transparent);
    background: color-mix(
      in srgb,
      var(--color-info) 5%,
      var(--color-surface-dark)
    );
  }

  :host([color="warning"]) .panel {
    border-color: color-mix(in srgb, var(--color-warning) 50%, transparent);
    background: color-mix(
      in srgb,
      var(--color-warning) 5%,
      var(--color-surface-dark)
    );
  }

  :host([color="error"]) .panel {
    border-color: color-mix(in srgb, var(--color-danger) 50%, transparent);
    background: color-mix(
      in srgb,
      var(--color-danger) 5%,
      var(--color-surface-dark)
    );
  }

  header {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: calc(1rem * var(--otai-density, 1));
    margin-bottom: calc(1.5rem * var(--otai-density, 1));
  }

  h2 {
    margin: 0;
    color: var(--color-text-1);
    font-size: 1.5rem;
    font-weight: 700;
    line-height: 1.25;
  }

  button {
    box-sizing: border-box;
    display: inline-flex;
    flex: none;
    align-items: center;
    justify-content: center;
    margin: 0;
    padding: 0.375rem;
    border: 1px solid transparent;
    border-radius: var(--radius-lg, 0.75rem);
    background: transparent;
    color: var(--color-text-1);
    cursor: pointer;
  }

  button:hover {
    background: var(--color-surface-lighter);
  }

  button:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-border-dark);
  }

  svg {
    display: block;
    width: 1.5rem;
    height: 1.5rem;
    fill: none;
    stroke: currentColor;
    stroke-width: 1.5;
    stroke-linecap: round;
    stroke-linejoin: round;
  }

  .body {
    min-width: 0;
  }

  footer {
    margin-top: calc(1.5rem * var(--otai-density, 1));
    border-top: 1px solid
      color-mix(in srgb, var(--color-border-dark) 40%, transparent);
    padding-top: calc(1.5rem * var(--otai-density, 1));
  }

  @media (prefers-reduced-motion: reduce) {
    .panel {
      animation: none;
    }
  }

  @keyframes rise {
    from {
      opacity: 0;
      transform: translateY(0.5rem) scale(0.98);
    }

    to {
      opacity: 1;
      transform: none;
    }
  }
`,U=class extends eo{constructor(){super(...arguments);this.title="";this.closeLabel="Close";this.closeOnOverlay=!0;this.open=!1;this.closedByHost=!1;this.onFooterSlot=()=>{let e=this.renderRoot.querySelector("footer");e instanceof HTMLElement&&e.hidden!==!this.footerFromChildren()&&this.requestUpdate()};this.onDialogClick=e=>{e.target!==e.currentTarget||!this.closeOnOverlay||this.dismiss()};this.onDialogKeydown=e=>{e.key!=="Escape"||!this.open||(e.preventDefault(),this.dismiss())};this.onCloseClick=()=>{this.dismiss()};this.onDialogClose=()=>{if(this.closedByHost)return;let e=this.open;this.open=!1,e&&this.dispatchEvent(new Event("close",{bubbles:!0,composed:!0}))}}updated(e){super.updated(e),e.has("open")&&this.syncDialog(),this.watchFooterSlots()}render(){let e=ro(this.title);return c`<dialog
      aria-labelledby=${e===null?p:"title"}
      @click=${this.onDialogClick}
      @close=${this.onDialogClose}
      @keydown=${this.onDialogKeydown}
    >
      <div class="panel">
        ${e===null?p:c`<header>
              <h2 id="title">${e}</h2>
              <button
                type="button"
                aria-label=${this.closeLabel}
                @click=${this.onCloseClick}
              >
                <svg viewBox="0 0 24 24" aria-hidden="true">
                  <path d="M6 18 18 6M6 6l12 12"></path>
                </svg>
              </button>
            </header>`}
        <div class="body"><slot></slot></div>
        <footer ?hidden=${!this.footerFromChildren()}>
          <slot name="footer" @slotchange=${this.onFooterSlot}></slot>
        </footer>
      </div>
    </dialog>`}syncDialog(){let e=this.dialogElement();if(this.open){e.open||e.showModal();return}e.open&&(this.closedByHost=!0,e.close(),this.closedByHost=!1)}dialogElement(){let e=this.renderRoot.querySelector("dialog");if(e instanceof HTMLDialogElement)return e;throw new Error(`${this.localName} rendered no dialog`)}footerFromChildren(){return[...this.children].some(e=>e.slot!=="footer"?!1:e instanceof HTMLSlotElement?e.assignedNodes({flatten:!0}).some(oo):!0)}watchFooterSlots(){for(let e of this.children)e instanceof HTMLSlotElement&&e.slot==="footer"&&(e.removeEventListener("slotchange",this.onFooterSlot),e.addEventListener("slotchange",this.onFooterSlot))}dismiss(){let e=this.dialogElement();if(!e.open){this.open=!1;return}e.close()}};U.styles=[h(v),to],n([a({type:String})],U.prototype,"title",2),n([a({type:String,attribute:"close-label"})],U.prototype,"closeLabel",2),n([a({type:Boolean,reflect:!0,attribute:"close-on-overlay"})],U.prototype,"closeOnOverlay",2),n([a({type:Boolean,reflect:!0})],U.prototype,"open",2),U=n([f(l.modal)],U);function ro(o){return o.length===0?null:o}function oo(o){return o instanceof HTMLElement?!0:(o.textContent??"").trim().length>0}var io=w(S(u,{value:"neutral",reflect:!1}),"md"),no=m`
  :host {
    display: inline-block;
    vertical-align: middle;
  }
`,H=class extends io{constructor(){super(...arguments);this.title="";this.closeOnOverlay=!0;this.buttonText="Open Modal";this.buttonVariant="solid";this.buttonColor="primary";this.buttonSize="md";this.dialogOpen=!1;this.trigger=so();this.dialog=ao();this.onOpen=()=>{this.dialogOpen=!0};this.onModalClose=()=>{this.dialogOpen=!1}}connectedCallback(){super.connectedCallback(),this.trigger.removeEventListener("click",this.onOpen),this.trigger.addEventListener("click",this.onOpen),this.dialog.removeEventListener("close",this.onModalClose),this.dialog.addEventListener("close",this.onModalClose)}disconnectedCallback(){this.trigger.removeEventListener("click",this.onOpen),this.dialog.removeEventListener("close",this.onModalClose),super.disconnectedCallback()}willUpdate(e){super.willUpdate(e),k(this.localName,"button-variant",this.buttonVariant,ze),k(this.localName,"button-color",this.buttonColor,et),k(this.localName,"button-size",this.buttonSize,tt),this.trigger.variant=this.buttonVariant,this.trigger.color=this.buttonColor,this.trigger.size=this.buttonSize,this.trigger.textContent=this.buttonText,this.dialog.title=this.title,this.dialog.color=this.color,this.dialog.size=this.size,this.dialog.closeOnOverlay=this.closeOnOverlay,this.dialog.open=this.dialogOpen}render(){return c`${this.trigger}${this.dialog}`}};H.styles=no,n([a({type:String})],H.prototype,"title",2),n([a({type:Boolean,reflect:!0,attribute:"close-on-overlay"})],H.prototype,"closeOnOverlay",2),n([a({type:String,attribute:"button-text"})],H.prototype,"buttonText",2),n([a({type:String,reflect:!0,useDefault:!0,attribute:"button-variant"})],H.prototype,"buttonVariant",2),n([a({type:String,reflect:!0,useDefault:!0,attribute:"button-color"})],H.prototype,"buttonColor",2),n([a({type:String,reflect:!0,useDefault:!0,attribute:"button-size"})],H.prototype,"buttonSize",2),n([T()],H.prototype,"dialogOpen",2),H=n([f(l.modalTrigger)],H);function so(){let o=document.createElement(l.button);if(!(o instanceof A))throw new Error(`${l.modalTrigger} could not create ${l.button}`);return o}function ao(){let o=document.createElement(l.modal);if(!(o instanceof U))throw new Error(`${l.modalTrigger} could not create ${l.modal}`);let t=document.createElement("slot"),e=document.createElement("slot");return e.name="footer",e.slot="footer",o.append(t,e),o}var lo=w(b(u),"md"),co=m`
  :host {
    box-sizing: border-box;
    display: block;
    overflow: visible;
    border: 1px solid var(--color-border-dark);
    border-radius: var(--radius-xl, 1rem);
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
  }

  header {
    overflow: hidden;
    border-bottom: 1px solid var(--color-border-dark);
    border-radius: var(--radius-xl, 1rem) var(--radius-xl, 1rem) 0 0;
    background: color-mix(in srgb, var(--color-surface-2) 60%, transparent);
    padding: calc(1.25rem * var(--otai-density, 1))
      calc(1.5rem * var(--otai-density, 1));
  }

  header[hidden] {
    display: none;
  }

  :host([size="sm"]) header {
    padding: calc(0.75rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
  }

  h2 {
    margin: 0;
    color: var(--color-text-1);
    font-size: 1.125rem;
    font-weight: 600;
    letter-spacing: -0.025em;
  }

  :host([size="sm"]) h2 {
    font-size: 0.875rem;
  }

  p {
    margin: calc(0.375rem * var(--otai-density, 1)) 0 0;
    color: var(--color-text-2);
    font-size: 0.875rem;
    line-height: 1.625;
  }

  :host([size="sm"]) p {
    margin-top: calc(0.25rem * var(--otai-density, 1));
    font-size: 0.75rem;
  }

  .body {
    padding: calc(1.5rem * var(--otai-density, 1));
  }

  :host([size="sm"]) .body {
    padding: calc(1rem * var(--otai-density, 1));
  }

  :host([flush]) .body {
    padding: 0;
  }
`,K=class extends lo{constructor(){super(...arguments);this.title="";this.subtitle="";this.flush=!1;this.headerSlotted=!1;this.onHeaderSlot=e=>{let r=e.currentTarget;r instanceof HTMLSlotElement&&(this.headerSlotted=r.assignedNodes().some(i=>{if(i instanceof Element)return!0;let s=i.textContent;return s!==null&&s.trim().length>0}))}}render(){let e=this.title.length>0?c`<h2>${this.title}</h2>`:p,r=this.title.length>0&&this.subtitle.length>0?c`<p>${this.subtitle}</p>`:p;return c`<header ?hidden=${!this.showHeader()}>
        <slot name="header" @slotchange=${this.onHeaderSlot}
          >${e}${r}</slot
        >
      </header>
      <div class="body"><slot></slot></div>`}showHeader(){return this.title.length>0||this.headerSlotted}};K.styles=[h(v),co],n([a({type:String})],K.prototype,"title",2),n([a({type:String})],K.prototype,"subtitle",2),n([a({type:Boolean,reflect:!0})],K.prototype,"flush",2),n([T()],K.prototype,"headerSlotted",2),K=n([f(l.sectionCard)],K);var uo=w(S(u,{value:"primary",reflect:!1}),"md"),po=m`
  :host {
    display: inline-block;
    vertical-align: middle;
    width: 1.5rem;
    height: 1.5rem;
  }

  span {
    box-sizing: border-box;
    display: block;
    width: 100%;
    height: 100%;
    border-style: solid;
    border-width: 2px;
    border-radius: 9999px;
    border-color: var(--ui-line-soft);
    border-top-color: var(--ui-ink);
    animation: spin 0.7s linear infinite;
  }

  :host([size="sm"]) {
    width: 1rem;
    height: 1rem;
  }

  :host([size="lg"]) {
    width: 2rem;
    height: 2rem;
  }

  @media (prefers-reduced-motion: reduce) {
    span {
      animation: none;
    }
  }

  @keyframes spin {
    to {
      transform: rotate(360deg);
    }
  }
`,pe=class extends uo{constructor(){super(...arguments);this.label=""}connectedCallback(){super.connectedCallback(),this.hasAttribute("role")||this.setAttribute("role","status"),this.setAttribute("aria-busy","true")}willUpdate(e){super.willUpdate(e);let r=this.label.trim();if(r.length===0)throw new Error(`${l.spinner} requires label`);this.setAttribute("aria-label",r)}render(){return c`<span aria-hidden="true"></span>`}};pe.styles=[h(C),po],n([a({type:String})],pe.prototype,"label",2),pe=n([f(l.spinner)],pe);var ho=I(u,$t,"info"),mo={info:"i",warning:"!",error:"!",success:"\u2713"},zt=0,fo=m`
  :host {
    position: relative;
    display: inline-block;
    flex-shrink: 0;
    vertical-align: middle;
    --tip-ink: var(--color-text-2);
    --tip-line: color-mix(in srgb, var(--color-border-dark) 60%, transparent);
    --tip-ink-hover: var(--color-brand-300);
    --tip-line-hover: var(--color-brand-400);
    --tip-ring: var(--color-brand-400);
    --tip-panel-line: var(--color-border-dark);
  }

  :host([variant="warning"]) {
    --tip-ink: var(--color-warning);
    --tip-line: color-mix(in srgb, var(--color-warning) 70%, transparent);
    --tip-ink-hover: var(--color-warning-dark);
    --tip-line-hover: var(--color-warning);
    --tip-ring: var(--color-warning);
    --tip-panel-line: color-mix(in srgb, var(--color-warning) 40%, transparent);
  }

  :host([variant="error"]) {
    --tip-ink: var(--color-danger);
    --tip-line: color-mix(in srgb, var(--color-danger) 70%, transparent);
    --tip-ink-hover: var(--color-danger);
    --tip-line-hover: var(--color-danger);
    --tip-ring: var(--color-danger);
    --tip-panel-line: color-mix(in srgb, var(--color-danger) 40%, transparent);
  }

  :host([variant="success"]) {
    --tip-ink: var(--color-success);
    --tip-line: color-mix(in srgb, var(--color-success) 70%, transparent);
    --tip-ink-hover: var(--color-success);
    --tip-line-hover: var(--color-success);
    --tip-ring: var(--color-success);
    --tip-panel-line: color-mix(in srgb, var(--color-success) 40%, transparent);
  }

  button {
    box-sizing: border-box;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 1.25rem;
    height: 1.25rem;
    margin: 0;
    padding: 0;
    border: 1px solid var(--tip-line);
    border-radius: 9999px;
    background: transparent;
    color: var(--tip-ink);
    font-family: inherit;
    font-size: 11px;
    font-weight: 600;
    line-height: 1;
    cursor: pointer;
  }

  button:hover {
    border-color: var(--tip-line-hover);
    color: var(--tip-ink-hover);
  }

  button:focus {
    outline: none;
  }

  button:focus-visible {
    outline: 2px solid var(--tip-ring);
    outline-offset: 2px;
  }

  div {
    display: none;
    pointer-events: none;
    position: absolute;
    top: 100%;
    right: 0;
    z-index: 30;
    box-sizing: border-box;
    width: 18rem;
    margin-top: 0.5rem;
    border: 1px solid var(--tip-panel-line);
    border-radius: 0.5rem;
    background: var(--color-bg-1);
    padding: 0.5rem 0.75rem;
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 0.75rem;
    line-height: 1.625;
    text-align: left;
    box-shadow:
      0 20px 25px -5px rgb(0 0 0 / 0.5),
      0 8px 10px -6px rgb(0 0 0 / 0.5);
  }

  :host(:hover) div,
  :host(:focus-within) div {
    display: block;
  }
`,he=class extends ho{constructor(){super(...arguments);this.label="";this.panelId=vo()}willUpdate(e){if(super.willUpdate(e),this.label.length===0)throw new Error(`${this.localName}: label is required.`)}render(){return c`<button
        type="button"
        aria-label=${this.label}
        aria-describedby=${this.panelId}
      >
        ${mo[this.variant]}
      </button>
      <div id=${this.panelId} role="tooltip"><slot></slot></div>`}};he.styles=[fo],n([a({type:String})],he.prototype,"label",2),he=n([f(l.tooltip)],he);function vo(){return zt+=1,`${l.tooltip}-${String(zt)}`}var bo="M16.704 4.153a.75.75 0 0 1 .143 1.052l-8 10.5a.75.75 0 0 1-1.127.075l-4.5-4.5a.75.75 0 0 1 1.06-1.06l3.894 3.893 7.48-9.817a.75.75 0 0 1 1.05-.143Z",go=m`
  :host {
    display: inline-flex;
    vertical-align: middle;
  }

  label {
    display: inline-flex;
    align-items: flex-start;
    gap: calc(0.5rem * var(--otai-density, 1));
    color: var(--color-text-2);
    font-family: inherit;
    font-size: 0.875rem;
    line-height: 1.25rem;
    cursor: pointer;
    user-select: none;
  }

  :host([disabled]) label {
    cursor: not-allowed;
    opacity: 0.5;
  }

  .box {
    position: relative;
    display: flex;
    flex-shrink: 0;
    align-items: center;
    justify-content: center;
    width: 1rem;
    height: 1rem;
    margin-top: 0.125rem;
    border: 1px solid var(--color-border-dark);
    border-radius: 0.25rem;
    background: var(--color-surface-1);
    color: transparent;
    transition:
      background-color 200ms,
      border-color 200ms,
      color 200ms;
  }

  label:hover .box {
    border-color: color-mix(in srgb, var(--color-brand-400) 50%, transparent);
  }

  :host([checked]) .box {
    border-color: var(--color-brand-500);
    background: var(--color-brand-600);
    color: var(--color-white);
  }

  :host([checked]) label:hover .box {
    border-color: var(--color-brand-500);
  }

  .box:has(input:focus-visible) {
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px color-mix(in srgb, var(--color-brand-500) 40%, transparent);
  }

  input {
    position: absolute;
    width: 1px;
    height: 1px;
    margin: -1px;
    padding: 0;
    overflow: hidden;
    clip: rect(0, 0, 0, 0);
    white-space: nowrap;
    border: 0;
  }

  input:focus {
    outline: none;
  }

  svg {
    width: 0.75rem;
    height: 0.75rem;
    fill: currentColor;
    opacity: 0;
  }

  :host([checked]) svg {
    opacity: 1;
  }
`,B=class extends b(u){constructor(){super();this.checked=!1;this.disabled=!1;this.name="";this.value="on";this.onChange=e=>{let r=e.target;if(r instanceof HTMLInputElement){if(this.disabled){r.checked=this.checked;return}this.checked=r.checked,this.dispatchEvent(new Event("change",{bubbles:!0,composed:!0}))}};this.internals=G(this)}updated(e){super.updated(e);let r=this.input();r.checked=this.checked,r.disabled=this.disabled,O(this.internals,this.checked&&!this.disabled?this.value:null)}render(){return c`<label>
      <span class="box">
        <input
          type="checkbox"
          name=${this.name.length===0?p:this.name}
          value=${this.value}
          ?disabled=${this.disabled}
          @change=${this.onChange}
        />
        <svg viewBox="0 0 20 20" aria-hidden="true">
          <path fill-rule="evenodd" clip-rule="evenodd" d=${bo}></path>
        </svg>
      </span>
      <span><slot></slot></span>
    </label>`}input(){let e=this.shadowRoot?.querySelector("input");if(e instanceof HTMLInputElement)return e;throw new Error(`${l.checkboxField} rendered no checkbox`)}};B.styles=[h(v),go],B.formAssociated=!0,B.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:Boolean,reflect:!0})],B.prototype,"checked",2),n([a({type:Boolean,reflect:!0})],B.prototype,"disabled",2),n([a({type:String,reflect:!0})],B.prototype,"name",2),n([a({type:String,reflect:!0,useDefault:!0})],B.prototype,"value",2),B=n([f(l.checkboxField)],B);var yo="M6.28 5.22a.75.75 0 0 0-1.06 1.06L8.94 10l-3.72 3.72a.75.75 0 1 0 1.06 1.06L10 11.06l3.72 3.72a.75.75 0 1 0 1.06-1.06L11.06 10l3.72-3.72a.75.75 0 0 0-1.06-1.06L10 8.94 6.28 5.22Z",xo=m`
  :host {
    display: block;
    font-family: inherit;
  }

  ul {
    display: flex;
    flex-direction: column;
    gap: calc(0.5rem * var(--otai-density, 1));
    margin: 0;
    padding: 0;
    list-style: none;
  }

  li {
    display: flex;
    align-items: center;
    gap: calc(0.5rem * var(--otai-density, 1));
  }

  input {
    box-sizing: border-box;
    min-width: 0;
    flex: 1 1 auto;
    margin: 0;
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.625rem * var(--otai-density, 1));
    border: 1px solid var(--color-border-dark);
    border-radius: 0.5rem;
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 0.875rem;
    transition:
      border-color 200ms,
      box-shadow 200ms;
  }

  input::placeholder {
    color: var(--color-text-dim);
  }

  input:focus {
    outline: none;
  }

  input:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-border-dark);
  }

  button {
    margin: 0;
    border: 1px solid var(--color-border-dark);
    background: transparent;
    color: var(--color-text-1);
    font-family: inherit;
    cursor: pointer;
  }

  button:focus {
    outline: none;
  }

  button:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-border-dark);
  }

  .remove {
    display: inline-flex;
    flex-shrink: 0;
    padding: calc(0.5rem * var(--otai-density, 1));
    border-radius: 0.375rem;
    color: var(--color-text-2);
  }

  .remove:hover {
    background: var(--color-surface-2);
    color: var(--color-text-1);
  }

  .remove svg {
    width: 1rem;
    height: 1rem;
    fill: currentColor;
  }

  .add {
    margin-top: calc(0.75rem * var(--otai-density, 1));
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    border-radius: 0.5rem;
    font-size: 0.875rem;
    font-weight: 500;
    line-height: 1.25rem;
  }

  .add:hover {
    background: var(--color-surface-dark);
  }
`,N=class extends b(u){constructor(){super(...arguments);this.items=null;this.addLabel="";this.removeLabel="";this.placeholder="";this.itemAriaLabel=null;this.focusIndex=null;this.onInput=e=>{let r=e.currentTarget,i=Nt(r);if(!(r instanceof HTMLInputElement)||i===null)return;e.stopPropagation();let s=Te(this.items).slice(),d=s.at(i);d===void 0||d===r.value||(s[i]=r.value,this.commit(s,null))};this.onAdd=()=>{let e=[...Te(this.items),""];this.commit(e,e.length-1)};this.onRemove=e=>{let r=Nt(e.currentTarget);if(r===null)return;let i=Te(this.items).filter((s,d)=>d!==r);this.commit(i,null)}}willUpdate(e){super.willUpdate(e),Pt("addLabel",this.addLabel),Pt("removeLabel",this.removeLabel),Ht(this.itemAriaLabel),Te(this.items)}updated(){let e=this.focusIndex;if(e===null)return;this.focusIndex=null;let r=this.shadowRoot?.querySelector(`input[data-index="${String(e)}"]`);r instanceof HTMLInputElement&&r.focus()}render(){let e=this.placeholder.length===0?p:this.placeholder;return c`<div>
      <ul>
        ${this.rows(e)}
      </ul>
      <button type="button" class="add" @click=${this.onAdd}>
        ${this.addLabel}
      </button>
    </div>`}rows(e){let r=Te(this.items),i=Ht(this.itemAriaLabel);return r.map((s,d)=>this.row(s,d,e,i))}row(e,r,i,s){let d=wo(s,r);return c`<li>
      <input
        type="text"
        data-index=${r}
        .value=${e}
        placeholder=${i}
        aria-label=${d}
        @input=${this.onInput}
      />
      <button
        type="button"
        class="remove"
        data-index=${r}
        aria-label=${this.removeLabel}
        @click=${this.onRemove}
      >
        <svg viewBox="0 0 20 20" aria-hidden="true">
          <path fill-rule="evenodd" clip-rule="evenodd" d=${yo}></path>
        </svg>
      </button>
    </li>`}commit(e,r){this.items=e,this.focusIndex=r;let i={items:e};this.dispatchEvent(new CustomEvent("change",{detail:i,bubbles:!0,composed:!0}))}};N.styles=[h(v),xo],N.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({attribute:!1})],N.prototype,"items",2),n([a({type:String,reflect:!0,useDefault:!0,attribute:"add-label"})],N.prototype,"addLabel",2),n([a({type:String,reflect:!0,useDefault:!0,attribute:"remove-label"})],N.prototype,"removeLabel",2),n([a({type:String,reflect:!0,useDefault:!0})],N.prototype,"placeholder",2),n([a({attribute:!1})],N.prototype,"itemAriaLabel",2),n([T()],N.prototype,"focusIndex",2),N=n([f(l.inputList)],N);function Pt(o,t){if(!(t.length>0))throw new Error(`${l.inputList} requires ${o}`)}function Ht(o){if(typeof o=="function")return o;throw new Error(`${l.inputList} requires itemAriaLabel`)}function wo(o,t){let e=o(t+1);if(typeof e=="string"&&e.length>0)return e;throw new Error(`${l.inputList} itemAriaLabel(${String(t+1)}) must return a name`)}function Te(o){if(!Array.isArray(o))throw new Error(`${l.inputList} requires items`);return o.map((t,e)=>So(t,e))}function So(o,t){if(typeof o=="string")return o;throw new Error(`${l.inputList} items[${String(t)}] must be a string`)}function Nt(o){if(!(o instanceof HTMLElement))return null;let t=o.dataset.index;if(t===void 0)return null;let e=Number(t);return!Number.isInteger(e)||e<0?null:e}var $o=m`
  :host {
    box-sizing: border-box;
    display: block;
    border: 1px solid var(--color-border-dark);
    border-radius: 0.5rem;
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 0.875rem;
    line-height: 1.25rem;
    cursor: pointer;
    user-select: none;
    transition:
      background-color 200ms,
      border-color 200ms,
      box-shadow 200ms;
  }

  :host([checked]) {
    border-color: color-mix(in srgb, var(--color-primary) 50%, transparent);
    background: color-mix(in srgb, var(--color-primary) 10%, transparent);
    box-shadow: 0 0 0 1px
      color-mix(in srgb, var(--color-primary) 40%, transparent);
  }

  :host(:focus-visible) {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-primary);
  }

  :host([disabled]) {
    cursor: not-allowed;
    opacity: 0.5;
    border-color: var(--color-border-dark);
    background: var(--color-surface-dark);
    box-shadow: none;
  }

  .row {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: calc(1rem * var(--otai-density, 1));
    padding: calc(1rem * var(--otai-density, 1))
      calc(1.25rem * var(--otai-density, 1));
  }

  .copy {
    min-width: 0;
  }

  .label {
    font-weight: 500;
    color: var(--color-text-2);
  }

  :host([checked]) .label {
    color: var(--color-primary-light);
  }

  .description {
    margin-top: calc(0.25rem * var(--otai-density, 1));
    color: var(--color-text-dim);
    font-weight: 400;
  }

  .description[hidden] {
    display: none;
  }

  .mark {
    display: flex;
    flex: none;
    align-items: center;
    justify-content: center;
    width: 1.25rem;
    height: 1.25rem;
    border: 2px solid var(--color-border-dark);
    border-radius: 9999px;
    color: transparent;
  }

  :host([checked]) .mark {
    border-color: var(--color-primary);
    color: var(--color-primary);
  }

  .dot {
    width: 0.625rem;
    height: 0.625rem;
    border-radius: 9999px;
    background: currentColor;
  }
`,R=class extends b(u){constructor(){super();this.value="";this.label="";this.description="";this.checked=!1;this.disabled=!1;this.descriptionSlotted=!1;this.groupHost=null;this.onClick=()=>{let e=this.groupHost;e===null||e.disabled||(this.focus(),e.choose(this))};this.onKeydown=e=>{let r=this.groupHost;if(!(r===null||r.disabled)){if(e.key===" "){e.preventDefault(),r.choose(this);return}r.move(this,e.key)&&e.preventDefault()}};this.onDescriptionSlot=()=>{this.requestUpdate()};this.addEventListener("click",this.onClick),this.addEventListener("keydown",this.onKeydown)}connectedCallback(){super.connectedCallback();let e=this.group();if(e===null)throw new Error(`${l.radioGroupOption} must be inside ${l.radioGroup}.`);this.groupHost=e,this.setAttribute("role","radio"),e.requestUpdate()}disconnectedCallback(){let e=this.groupHost;this.groupHost=null,super.disconnectedCallback(),e?.isConnected===!0&&e.requestUpdate()}willUpdate(e){super.willUpdate(e),this.descriptionSlotted=[...this.children].some(i=>i.getAttribute("slot")!=="description"?!1:i.textContent.trim().length>0);let r=this.group()??this.groupHost;this.checked=r?.value===this.value,this.disabled=r?.disabled===!0,this.tabIndex=this.checked&&!this.disabled?0:-1,this.setAttribute("aria-checked",this.checked?"true":"false")}render(){let e=this.description.length>0?this.description:p;return c`<div class="row">
      <div class="copy">
        <div class="label">${this.label}</div>
        <div class="description" ?hidden=${!this.showDescription()}>
          <slot name="description" @slotchange=${this.onDescriptionSlot}
            >${e}</slot
          >
        </div>
      </div>
      <div class="mark" aria-hidden="true"><div class="dot"></div></div>
    </div>`}optionValue(){if(this.value.length===0)throw new Error(`${l.radioGroupOption}: value is empty.`);return this.value}showDescription(){return this.description.length>0||this.descriptionSlotted}group(){let e=this.parentElement;return e!==null&&ko(e)?e:null}};R.styles=[h(v),$o],n([a({type:String,reflect:!0,useDefault:!0})],R.prototype,"value",2),n([a({type:String,reflect:!0,useDefault:!0})],R.prototype,"label",2),n([a({type:String,reflect:!0,useDefault:!0})],R.prototype,"description",2),n([a({type:Boolean,reflect:!0})],R.prototype,"checked",2),n([a({type:Boolean,reflect:!0})],R.prototype,"disabled",2),n([T()],R.prototype,"descriptionSlotted",2),R=n([f(l.radioGroupOption)],R);function ko(o){return o.tagName===l.radioGroup.toUpperCase()&&typeof o.choose=="function"&&typeof o.move=="function"}var Eo=m`
  :host {
    display: block;
    font-family: inherit;
  }

  .label {
    display: block;
    margin: 0 0 calc(0.75rem * var(--otai-density, 1));
    color: var(--color-text-2);
    font-size: 0.875rem;
    font-weight: 500;
    line-height: 1.25rem;
  }

  .description {
    margin: 0 0 calc(0.75rem * var(--otai-density, 1));
    color: var(--color-text-dim);
    font-size: 0.875rem;
    line-height: 1.25rem;
  }

  .description[hidden] {
    display: none;
  }

  .options {
    display: flex;
    flex-direction: column;
    gap: calc(0.5rem * var(--otai-density, 1));
  }
`,Z=class extends b(u){constructor(){super(...arguments);this.label="";this.value="";this.disabled=!1;this.descriptionSlotted=!1;this.onDescriptionSlot=()=>{this.requestUpdate()};this.onOptionsSlot=()=>{this.requestUpdate()}}willUpdate(e){super.willUpdate(e),To(this.label);let r=Co(this);Lo(this.value,r),this.descriptionSlotted=_o(this)}updated(e){if(super.updated(e),!(!e.has("value")&&!e.has("disabled")))for(let r of ot(this))r.requestUpdate()}render(){return c`<div id="label" class="label">${this.label}</div>
      <div class="description" ?hidden=${!this.descriptionSlotted}>
        <slot name="description" @slotchange=${this.onDescriptionSlot}></slot>
      </div>
      <div
        class="options"
        role="radiogroup"
        aria-labelledby="label"
        aria-disabled=${this.disabled?"true":"false"}
      >
        <slot @slotchange=${this.onOptionsSlot}></slot>
      </div>`}choose(e){this.disabled||e.parentElement!==this||this.selectValue(e.optionValue())}move(e,r){if(this.disabled)return!1;let i=ot(this),s=i.indexOf(e),d=s<0?null:Ro(s,i.length,r),g=d===null?void 0:i[d];return g===void 0?!1:(this.selectValue(g.optionValue()),g.focus(),!0)}selectValue(e){if(this.value===e)return;this.value=e;let r={value:e};this.dispatchEvent(new CustomEvent("change",{detail:r,bubbles:!0,composed:!0}))}};Z.styles=[h(v),Eo],n([a({type:String,reflect:!0,useDefault:!0})],Z.prototype,"label",2),n([a({type:String,reflect:!0,useDefault:!0})],Z.prototype,"value",2),n([a({type:Boolean,reflect:!0})],Z.prototype,"disabled",2),n([T()],Z.prototype,"descriptionSlotted",2),Z=n([f(l.radioGroup)],Z);function To(o){if(o.length===0)throw new Error(`${l.radioGroup} requires label`)}function ot(o){return[...o.children].filter(t=>t instanceof R)}function Co(o){for(let e of o.children)if(!(e instanceof R)&&e.getAttribute("slot")!=="description")throw new Error(`${l.radioGroup} child <${e.localName}> is not an option.`);let t=ot(o);if(t.length===0)throw new Error(`${l.radioGroup} requires options`);return t.forEach((e,r)=>{if(Ao(e,r),t.findIndex(s=>s.value===e.value)!==r)throw new Error(`${l.radioGroup} options[${String(r)}] repeats a value`)}),t}function Ao(o,t){if(o.value.length===0)throw new Error(`${l.radioGroup} options[${String(t)}] needs a value`);if(o.label.length===0)throw new Error(`${l.radioGroup} options[${String(t)}] needs a label`)}function Lo(o,t){if(o.length===0)throw new Error(`${l.radioGroup} requires value`);if(!t.some(r=>r.optionValue()===o))throw new Error(`${l.radioGroup} value "${o}" is not an option.`)}function Ro(o,t,e){return t===0?null:e==="Home"?0:e==="End"?t-1:e==="ArrowRight"||e==="ArrowDown"?(o+1)%t:e==="ArrowLeft"||e==="ArrowUp"?(o-1+t)%t:null}function _o(o){return[...o.children].some(t=>t.getAttribute("slot")!=="description"?!1:t.textContent.trim().length>0)}var Io=w(b(u),"md"),Mo=m`
  :host {
    display: inline-flex;
    vertical-align: middle;
    font-family: inherit;
  }

  .field {
    display: flex;
    flex-direction: column;
    gap: calc(0.375rem * var(--otai-density, 1));
  }

  .label {
    color: var(--color-text-dim);
    font-size: 0.75rem;
    font-weight: 600;
    letter-spacing: 0.025em;
    line-height: 1rem;
    text-transform: uppercase;
  }

  .track {
    display: inline-flex;
    flex-wrap: wrap;
    gap: calc(0.25rem * var(--otai-density, 1));
    padding: calc(0.25rem * var(--otai-density, 1));
    border: 1px solid var(--color-border-dark);
    border-radius: var(--radius-xl, 1rem);
    background: var(--color-surface-dark);
  }

  button {
    margin: 0;
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    border: 0;
    border-radius: 0.5rem;
    background: transparent;
    color: var(--color-text-dim);
    font-family: inherit;
    font-size: 0.875rem;
    font-weight: 500;
    line-height: 1.25rem;
    cursor: pointer;
    user-select: none;
    transition:
      background-color 150ms,
      color 150ms;
  }

  :host([size="sm"]) button {
    padding: calc(0.25rem * var(--otai-density, 1))
      calc(0.625rem * var(--otai-density, 1));
    font-size: 0.75rem;
    line-height: 1rem;
  }

  :host([size="lg"]) button {
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
    font-size: 1rem;
    line-height: 1.5rem;
  }

  button:hover:not(:disabled):not([aria-checked="true"]) {
    background: var(--color-surface-lighter);
    color: var(--color-white);
  }

  button[aria-checked="true"] {
    background: var(--color-primary);
    color: var(--color-white);
    box-shadow: var(--shadow-sm);
  }

  button:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-primary);
  }

  button:disabled {
    cursor: not-allowed;
    opacity: 0.4;
  }

  button:disabled:hover {
    background: transparent;
    color: var(--color-text-dim);
  }
`,Y=class extends Io{constructor(){super(...arguments);this.label="";this.options=null;this.value=null;this.focusIndex=null;this.onClick=e=>{let r=Vt(e.currentTarget);r!==null&&this.select(r,!1)};this.onKeydown=e=>{let r=Vt(e.currentTarget),i=this.options;if(r===null||i===null)return;let s=Do(r,i,e.key);s!==null&&(e.preventDefault(),this.select(s,!0))}}willUpdate(e){super.willUpdate(e),Po(this.label);let r=qt(this.options);Ho(this.value,r)}updated(){let e=this.focusIndex;if(e===null)return;this.focusIndex=null;let r=this.shadowRoot?.querySelector(`button[data-index="${String(e)}"]`);r instanceof HTMLButtonElement&&r.focus()}render(){let e=qt(this.options),r=zo(e,this.value);return c`<div class="field">
      <div id="label" class="label">${this.label}</div>
      <div class="track" role="radiogroup" aria-labelledby="label">
        ${this.segments(e,r)}
      </div>
    </div>`}segments(e,r){return e.map((i,s)=>this.segment(i,s,r))}segment(e,r,i){let s=Object.is(e.value,this.value),d=e.disabled===!0,g=e.hint??p;return c`<button
      type="button"
      role="radio"
      data-index=${r}
      aria-checked=${s?"true":"false"}
      ?disabled=${d}
      tabindex=${r===i?"0":"-1"}
      title=${g}
      @click=${this.onClick}
      @keydown=${this.onKeydown}
    >
      ${e.label}
    </button>`}select(e,r){let i=this.options;if(i===null)return;let s=i.at(e);if(s===void 0||s.disabled===!0||(r&&(this.focusIndex=e),Object.is(s.value,this.value)))return;this.value=s.value;let d={value:s.value};this.dispatchEvent(new CustomEvent("change",{detail:d,bubbles:!0,composed:!0}))}};Y.styles=[h(v),Mo],Y.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,reflect:!0})],Y.prototype,"label",2),n([a({attribute:!1})],Y.prototype,"options",2),n([a({attribute:!1})],Y.prototype,"value",2),Y=n([f(l.segmentedControl)],Y);function Vt(o){if(!(o instanceof HTMLButtonElement))return null;let t=o.dataset.index;if(t===void 0)return null;let e=Number(t);return Number.isInteger(e)?e:null}function Do(o,t,e){return e==="Home"?Ut(t,0,1):e==="End"?Ut(t,t.length-1,-1):e==="ArrowRight"||e==="ArrowDown"?Bt(t,o,1):e==="ArrowLeft"||e==="ArrowUp"?Bt(t,o,-1):null}function Ut(o,t,e){let r=o.length;for(let i=0;i<r;i+=1){let s=t+e*i;if(it(o,s))return s}return null}function Bt(o,t,e){let r=o.length;for(let i=1;i<r;i+=1){let s=(t+e*i+r)%r;if(it(o,s))return s}return null}function it(o,t){let e=o.at(t);return e!==void 0&&e.disabled!==!0}function zo(o,t){let e=o.findIndex(r=>Object.is(r.value,t));return it(o,e)?e:o.findIndex(r=>r.disabled!==!0)}function Po(o){if(o.length===0)throw new Error(`${l.segmentedControl} requires label`)}function qt(o){if(!Array.isArray(o)||o.length===0)throw new Error(`${l.segmentedControl} requires options`);let t=o.map((e,r)=>No(e,r));return Wo(t),t}function Ho(o,t){if(typeof o!="string"&&(typeof o!="number"||!Number.isFinite(o)))throw new Error(`${l.segmentedControl} requires value`);if(!t.some(r=>Object.is(r.value,o)))throw new Error(`${l.segmentedControl} value "${String(o)}" is not an option.`)}function No(o,t){if(typeof o!="object"||o===null)throw new Error(`${l.segmentedControl} options[${String(t)}] is not an option`);if(!("value"in o)||!("label"in o))throw new Error(`${l.segmentedControl} options[${String(t)}] needs a value and a label`);let e={value:Vo(o.value,t),label:Uo(o.label,t)};return"hint"in o&&o.hint!==void 0&&(e.hint=Bo(o.hint,t)),"disabled"in o&&o.disabled!==void 0&&(e.disabled=qo(o.disabled,t)),e}function Vo(o,t){if(typeof o=="string"||typeof o=="number"&&Number.isFinite(o))return o;throw new Error(`${l.segmentedControl} options[${String(t)}] needs a value`)}function Uo(o,t){if(typeof o!="string"||o.length===0)throw new Error(`${l.segmentedControl} options[${String(t)}] needs a label`);return o}function Bo(o,t){if(typeof o=="string"&&o.length>0)return o;throw new Error(`${l.segmentedControl} options[${String(t)}] hint must be text`)}function qo(o,t){if(typeof o=="boolean")return o;throw new Error(`${l.segmentedControl} options[${String(t)}] disabled must be a boolean`)}function Wo(o){o.forEach((t,e)=>{if(o.findIndex(i=>Object.is(i.value,t.value))!==e)throw new Error(`${l.segmentedControl} options[${String(e)}] repeats a value`)})}var Wt={ATTRIBUTE:1,CHILD:2,PROPERTY:3,BOOLEAN_ATTRIBUTE:4,EVENT:5,ELEMENT:6},Ot=o=>(...t)=>({_$litDirective$:o,values:t}),He=class{constructor(t){}get _$AU(){return this._$AM._$AU}_$AT(t,e,r){this._$Ct=t,this._$AM=e,this._$Ci=r}_$AS(t,e){return this.update(t,e)}update(t,e){return this.render(...e)}};var Ft="important",Oo=" !"+Ft,jt=Ot(class extends He{constructor(o){if(super(o),o.type!==Wt.ATTRIBUTE||o.name!=="style"||o.strings?.length>2)throw Error("The `styleMap` directive must be used in the `style` attribute and must be the only part in the attribute.")}render(o){return Object.keys(o).reduce((t,e)=>{let r=o[e];return r==null?t:t+`${e=e.includes("-")?e:e.replace(/(?:^(webkit|moz|ms|o)|)(?=[A-Z])/g,"-$&").toLowerCase()}:${r};`},"")}update(o,[t]){let{style:e}=o.element;if(this.ft===void 0)return this.ft=new Set(Object.keys(t)),this.render(t);for(let r of this.ft)t[r]==null&&(this.ft.delete(r),r.includes("-")?e.removeProperty(r):e[r]=null);for(let r in t){let i=t[r];if(i!=null){this.ft.add(r);let s=typeof i=="string"&&i.endsWith(Oo);r.includes("-")||s?e.setProperty(r,s?i.slice(0,-11):i,s?Ft:""):e[r]=i}}return te}});var Fo=12,jo="M5.22 8.22a.75.75 0 0 1 1.06 0L10 11.94l3.72-3.72a.75.75 0 1 1 1.06 1.06l-4.25 4.25a.75.75 0 0 1-1.06 0L5.22 9.28a.75.75 0 0 1 0-1.06Z",Gt=0,Go=m`
  :host {
    display: block;
    width: 100%;
    font-family: inherit;
    font-size: 0.875rem;
    line-height: 1.25rem;
  }

  .field {
    position: relative;
  }

  button {
    box-sizing: border-box;
    position: relative;
    display: block;
    width: 100%;
    margin: 0;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(2.5rem * var(--otai-density, 1))
      calc(0.5rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    border: 1px solid var(--color-border-dark);
    border-radius: 0.5rem;
    background: var(--color-surface-1);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: inherit;
    line-height: inherit;
    text-align: left;
    cursor: pointer;
  }

  button:focus {
    outline: none;
  }

  button:focus-visible {
    border-color: var(--color-brand-500);
    box-shadow: 0 0 0 2px
      color-mix(in srgb, var(--color-brand-500) 20%, transparent);
  }

  .open button {
    border-color: var(--color-brand-500);
    border-bottom-width: 0;
    border-radius: 0.5rem 0.5rem 0 0;
  }

  :host([disabled]) button {
    cursor: not-allowed;
    opacity: 0.5;
  }

  .label {
    display: block;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .chevron {
    position: absolute;
    top: 0;
    right: 0;
    bottom: 0;
    display: flex;
    align-items: center;
    padding-right: calc(0.75rem * var(--otai-density, 1));
    pointer-events: none;
    color: var(--color-text-2);
  }

  svg {
    width: 1rem;
    height: 1rem;
    fill: currentColor;
    transition: transform 200ms;
  }

  .open svg {
    transform: rotate(180deg);
  }

  .menu {
    position: fixed;
    z-index: 80;
    box-sizing: border-box;
    margin: 0;
    padding: 0;
    list-style: none;
    border: 1px solid var(--color-brand-500);
    border-top-width: 0;
    border-radius: 0 0 0.5rem 0.5rem;
    background: var(--color-surface-1);
    color: var(--color-text-1);
    box-shadow:
      0 10px 15px -3px
        color-mix(in srgb, var(--color-background-dark) 55%, transparent),
      0 4px 6px -4px
        color-mix(in srgb, var(--color-background-dark) 55%, transparent);
  }

  .menu.long {
    max-height: 20rem;
    overflow-y: auto;
    scrollbar-width: thin;
    scrollbar-color: var(--color-text-dim) transparent;
  }

  .option {
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    cursor: pointer;
  }

  .option.active {
    background: var(--color-brand-600);
    color: var(--color-white);
  }

  .option.selected {
    background: color-mix(in srgb, var(--color-brand-600) 25%, transparent);
  }

  .option.disabled {
    color: var(--color-text-dim);
    cursor: not-allowed;
    opacity: 0.6;
  }
`,V=class extends b(u){constructor(){super(...arguments);this.options=null;this.value="";this.disabled=!1;this.open=!1;this.activeIndex=0;this.menuBox={top:"0px",left:"0px",width:"0px"};this.fieldId=Ko();this.followFrame=0;this.onToggle=()=>{if(!this.disabled){if(this.open){this.open=!1;return}this.openMenu()}};this.onKeydown=e=>{if(!this.disabled){if(e.key==="ArrowDown"){e.preventDefault(),this.move(1);return}if(e.key==="ArrowUp"){e.preventDefault(),this.move(-1);return}if(e.key==="Home"&&this.open){e.preventDefault(),this.activeIndex=nt(ae(this.options),"");return}if(e.key==="End"&&this.open){e.preventDefault(),this.activeIndex=Jo(ae(this.options));return}if(e.key==="Escape"){this.open&&(e.preventDefault(),this.open=!1);return}if(e.key==="Tab"){this.open=!1;return}if(e.key==="Enter"||e.key===" "){if(e.preventDefault(),!this.open){this.openMenu();return}this.choose(this.activeIndex)}}};this.onOptionClick=e=>{let r=Kt(e.currentTarget);r!==null&&this.choose(r)};this.onOptionHover=e=>{let r=Kt(e.currentTarget);if(r===null)return;let i=Ne(ae(this.options),r);i===void 0||i.disabled===!0||(this.activeIndex=r)};this.onPointerDown=e=>{!this.open||e.composedPath().includes(this)||(this.open=!1)};this.onViewport=()=>{!this.open||this.followFrame!==0||(this.followFrame=window.requestAnimationFrame(()=>{this.followFrame=0,this.open&&this.placeMenu()}))}}connectedCallback(){super.connectedCallback(),this.ownerDocument.addEventListener("pointerdown",this.onPointerDown),window.addEventListener("scroll",this.onViewport,!0),window.addEventListener("resize",this.onViewport)}disconnectedCallback(){this.cancelFollow(),this.ownerDocument.removeEventListener("pointerdown",this.onPointerDown),window.removeEventListener("scroll",this.onViewport,!0),window.removeEventListener("resize",this.onViewport),super.disconnectedCallback()}willUpdate(e){super.willUpdate(e);let r=ae(this.options);if(typeof this.value!="string")throw new Error(`${l.selectField} value must be a string`);this.disabled&&this.open&&(this.open=!1),this.open&&!Zt(this.activeIndex,r.length)&&(this.activeIndex=nt(r,this.value))}render(){let e=ae(this.options);return c`<div class=${this.open?"field open":"field"}>
      <button
        type="button"
        id=${this.fieldId}
        ?disabled=${this.disabled}
        aria-haspopup="listbox"
        aria-expanded=${this.open?"true":"false"}
        aria-controls=${this.open?this.listId():p}
        aria-activedescendant=${this.open?this.optionId(this.activeIndex):p}
        @click=${this.onToggle}
        @keydown=${this.onKeydown}
      >
        <span class="label">${Yo(e,this.value)}</span>
        <span class="chevron">
          <svg viewBox="0 0 20 20" aria-hidden="true">
            <path
              fill-rule="evenodd"
              clip-rule="evenodd"
              d=${jo}
            ></path>
          </svg>
        </span>
      </button>
      ${this.open?this.menu(e):p}
    </div>`}menu(e){let r=e.length>Fo;return c`<ul
      class=${r?"menu long":"menu"}
      id=${this.listId()}
      role="listbox"
      aria-labelledby=${this.fieldId}
      style=${jt({top:this.menuBox.top,left:this.menuBox.left,width:this.menuBox.width})}
    >
      ${e.map((i,s)=>this.optionRow(i,s))}
    </ul>`}optionRow(e,r){return c`<li
      id=${this.optionId(r)}
      class=${Qo(e,r,this.activeIndex,this.value)}
      role="option"
      data-index=${r}
      aria-selected=${e.value===this.value?"true":"false"}
      aria-disabled=${e.disabled===!0?"true":"false"}
      title=${e.title??p}
      @pointerenter=${this.onOptionHover}
      @click=${this.onOptionClick}
    >
      ${e.label}
    </li>`}listId(){return`${this.fieldId}-list`}optionId(e){return`${this.fieldId}-option-${String(e)}`}openMenu(){let e=ae(this.options);this.activeIndex=nt(e,this.value),this.placeMenu(),this.open=!0}move(e){let r=ae(this.options);if(!this.open){this.openMenu();return}this.activeIndex=Xo(r,this.activeIndex,e)}choose(e){let r=Ne(ae(this.options),e);r===void 0||r.disabled===!0||(this.open=!1,r.value!==this.value&&(this.value=r.value,this.dispatchEvent(new Event("change",{bubbles:!0,composed:!0}))))}placeMenu(){let e=this.renderRoot.querySelector("button");if(!(e instanceof HTMLButtonElement))return;let r=e.getBoundingClientRect(),i={top:`${String(r.bottom-1)}px`,left:`${String(r.left)}px`,width:`${String(r.width)}px`};this.menuBox.top===i.top&&this.menuBox.left===i.left&&this.menuBox.width===i.width||(this.menuBox=i)}cancelFollow(){this.followFrame!==0&&(window.cancelAnimationFrame(this.followFrame),this.followFrame=0)}};V.styles=[h(v),Go],V.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({attribute:!1})],V.prototype,"options",2),n([a()],V.prototype,"value",2),n([a({type:Boolean,reflect:!0})],V.prototype,"disabled",2),n([T()],V.prototype,"open",2),n([T()],V.prototype,"activeIndex",2),n([T()],V.prototype,"menuBox",2),V=n([f(l.selectField)],V);function Ko(){return Gt+=1,`${l.selectField}-${String(Gt)}`}function ae(o){if(!Array.isArray(o))throw new Error(`${l.selectField} requires options`);let t=new Set;return o.map((e,r)=>{let i=Zo(e,r);if(t.has(i.value))throw new Error(`${l.selectField} options[${String(r)}] repeats value "${i.value}"`);return t.add(i.value),i})}function Zo(o,t){if(typeof o!="object"||o===null)throw new Error(`${l.selectField} options[${String(t)}] is not an option`);if(!("value"in o)||typeof o.value!="string")throw new Error(`${l.selectField} options[${String(t)}] needs a value`);if(!("label"in o)||typeof o.label!="string")throw new Error(`${l.selectField} options[${String(t)}] needs a label`);let e={value:o.value,label:o.label};if("disabled"in o&&o.disabled!==void 0){if(typeof o.disabled!="boolean")throw new Error(`${l.selectField} options[${String(t)}] disabled must be a boolean`);e.disabled=o.disabled}if("title"in o&&o.title!==void 0){if(typeof o.title!="string")throw new Error(`${l.selectField} options[${String(t)}] title must be a string`);e.title=o.title}return e}function Yo(o,t){let e=o.find(r=>r.value===t);return e===void 0?t:e.label}function Qo(o,t,e,r){return o.disabled===!0?"option disabled":t===e?"option active":o.value===r?"option selected":"option"}function nt(o,t){let e=o.findIndex(i=>i.value===t&&i.disabled!==!0);if(e>=0)return e;let r=o.findIndex(i=>i.disabled!==!0);return r>=0?r:0}function Jo(o){for(let t=o.length-1;t>=0;t-=1){let e=Ne(o,t);if(e!==void 0&&e.disabled!==!0)return t}return 0}function Xo(o,t,e){let r=o.length;if(r===0)return 0;let i=t;for(let s=0;s<r;s+=1){i=(i+e+r)%r;let d=Ne(o,i);if(d!==void 0&&d.disabled!==!0)return i}return t}function Ne(o,t){if(Zt(t,o.length))return o[t]}function Zt(o,t){return o>=0&&o<t}function Kt(o){if(!(o instanceof HTMLElement))return null;let t=Number(o.dataset.index);return Number.isInteger(t)?t:null}var ei=w(S(b(u),{value:"neutral",reflect:!0}),"md"),ti="M5.22 8.22a.75.75 0 0 1 1.06 0L10 11.94l3.72-3.72a.75.75 0 1 1 1.06 1.06l-4.25 4.25a.75.75 0 0 1-1.06 0L5.22 9.28a.75.75 0 0 1 0-1.06Z",ri=m`
  :host {
    display: block;
    width: 100%;
    --field-border: var(--color-border-dark);
    --field-ring: var(--color-border-dark);
  }

  :host([color="primary"]) {
    --field-border: color-mix(in srgb, var(--color-primary) 50%, transparent);
    --field-ring: var(--color-primary);
  }

  :host([color="success"]) {
    --field-border: color-mix(in srgb, var(--color-success) 50%, transparent);
    --field-ring: var(--color-success);
  }

  :host([color="info"]) {
    --field-border: color-mix(in srgb, var(--color-info) 50%, transparent);
    --field-ring: var(--color-info);
  }

  :host([color="warning"]) {
    --field-border: color-mix(in srgb, var(--color-warning) 50%, transparent);
    --field-ring: var(--color-warning);
  }

  :host([color="error"]) {
    --field-border: color-mix(in srgb, var(--color-danger) 50%, transparent);
    --field-ring: var(--color-danger);
  }

  .field {
    position: relative;
    display: block;
  }

  select {
    box-sizing: border-box;
    display: block;
    width: 100%;
    margin: 0;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(2.25rem * var(--otai-density, 1))
      calc(0.5rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    appearance: none;
    border: 1px solid var(--field-border);
    border-radius: 0.5rem;
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 1rem;
    cursor: pointer;
    transition:
      border-color 200ms,
      box-shadow 200ms,
      opacity 200ms;
  }

  select:focus {
    outline: none;
  }

  select:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 0.5rem var(--color-background-dark),
      0 0 0 calc(0.5rem + 2px) var(--field-ring);
  }

  :host([size="sm"]) select {
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(2rem * var(--otai-density, 1))
      calc(0.375rem * var(--otai-density, 1))
      calc(0.625rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) select {
    padding: calc(0.75rem * var(--otai-density, 1))
      calc(2.75rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([disabled]) select {
    cursor: not-allowed;
    opacity: 0.5;
  }

  svg {
    position: absolute;
    top: 50%;
    right: 0.75rem;
    width: 1.25rem;
    height: 1.25rem;
    transform: translateY(-50%);
    fill: currentColor;
    color: var(--color-text-dim);
    pointer-events: none;
  }
`,M=class extends ei{constructor(){super();this.lightObserver=new MutationObserver(()=>{this.requestUpdate()});this.placeholder="";this.disabled=!1;this.value="";this.options=null;this.name="";this.required=!1;this.onChange=e=>{let r=e.currentTarget;if(r instanceof HTMLSelectElement){if(e.stopPropagation(),this.disabled){r.value=this.value;return}this.value=r.value,this.dispatchEvent(new Event("input",{bubbles:!0,composed:!0})),this.dispatchEvent(new Event("change",{bubbles:!0,composed:!0}))}};this.internals=G(this)}connectedCallback(){super.connectedCallback(),this.lightObserver.observe(this,{childList:!0,subtree:!0,characterData:!0})}disconnectedCallback(){this.lightObserver.disconnect(),super.disconnectedCallback()}willUpdate(e){super.willUpdate(e);let r=this.choices();ni(this.value,this.placeholder,r)}updated(e){super.updated(e);let r=this.field();r.value=this.value,r.disabled=this.disabled,O(this.internals,this.disabled?null:this.value),be(this.internals,r,this.required&&!this.disabled,this.value.length===0)}render(){let e=this.choices();return c`<div class="field">
      <select
        name=${this.name.length===0?p:this.name}
        ?required=${this.required}
        ?disabled=${this.disabled}
        @change=${this.onChange}
      >
        ${this.placeholderOption()}${this.optionTags(e)}
      </select>
      <svg viewBox="0 0 20 20" aria-hidden="true">
        <path fill-rule="evenodd" clip-rule="evenodd" d=${ti}></path>
      </svg>
    </div>`}choices(){return this.options!==null?Yt(this.options):Yt(oi(this))}placeholderOption(){return this.placeholder.length===0?p:c`<option value="" disabled>${this.placeholder}</option>`}optionTags(e){return e.map(r=>this.optionTag(r))}field(){let e=this.shadowRoot?.querySelector("select");if(e instanceof HTMLSelectElement)return e;throw new Error(`${l.select} rendered no select`)}optionTag(e){return c`<option value=${e.value}>${e.label}</option>`}};M.styles=[h(v),ri],M.formAssociated=!0,M.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,reflect:!0,useDefault:!0})],M.prototype,"placeholder",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],M.prototype,"disabled",2),n([a({type:String})],M.prototype,"value",2),n([a({attribute:!1})],M.prototype,"options",2),n([a({type:String,reflect:!0})],M.prototype,"name",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],M.prototype,"required",2),M=n([f(l.select)],M);function oi(o){return[...o.querySelectorAll(":scope > option")].map(t=>{if(!(t instanceof HTMLOptionElement))throw new Error(`${l.select} child is not an option`);return{value:t.value,label:t.label||t.textContent||""}})}function Yt(o){if(!Array.isArray(o)||o.length===0)throw new Error(`${l.select} requires options`);let t=new Set;return o.map((e,r)=>ii(e,r,t))}function ii(o,t,e){let r=`${l.select} options[${String(t)}]`;if(typeof o!="object"||o===null)throw new Error(`${r} is not an option`);if(!("value"in o)||typeof o.value!="string")throw new Error(`${r} needs a value`);if(!("label"in o)||typeof o.label!="string")throw new Error(`${r} needs a label`);if(o.value.length>0&&o.label.length===0)throw new Error(`${r} needs a label`);if(e.has(o.value))throw new Error(`${l.select} options value "${o.value}" is repeated`);return e.add(o.value),{value:o.value,label:o.label}}function ni(o,t,e){if(o.length===0){let r=e.some(i=>i.value.length===0);if(t.length===0&&!r)throw new Error(`${l.select} needs a placeholder when value is empty`);return}if(!e.some(r=>r.value===o))throw new Error(`${l.select} value "${o}" is not an option`)}var si=["default","error","success"];function Ve(o,t){class e extends o{constructor(...s){super(...s);this.validation=t}willUpdate(s){super.willUpdate(s),k(this.localName,"validation",this.validation,si)}}return n([a({type:String,reflect:!0,useDefault:!0})],e.prototype,"validation",2),e}var ai=Ve(w(S(b(u),{value:"neutral",reflect:!0}),"md"),"default"),li=m`
  :host {
    display: block;
    width: 100%;
    --field-border: var(--color-border-dark);
    --field-ring: var(--color-border-dark);
  }

  :host([color="primary"]) {
    --field-border: color-mix(in srgb, var(--color-primary) 50%, transparent);
    --field-ring: var(--color-primary);
  }

  :host([color="success"]) {
    --field-border: color-mix(in srgb, var(--color-success) 50%, transparent);
    --field-ring: var(--color-success);
  }

  :host([color="info"]) {
    --field-border: color-mix(in srgb, var(--color-info) 50%, transparent);
    --field-ring: var(--color-info);
  }

  :host([color="warning"]) {
    --field-border: color-mix(in srgb, var(--color-warning) 50%, transparent);
    --field-ring: var(--color-warning);
  }

  :host([color="error"]) {
    --field-border: color-mix(in srgb, var(--color-danger) 50%, transparent);
    --field-ring: var(--color-danger);
  }

  :host([validation="error"]) {
    --field-border: var(--color-danger);
    --field-ring: var(--color-danger);
  }

  :host([validation="success"]) {
    --field-border: var(--color-success);
    --field-ring: var(--color-success);
  }

  input {
    box-sizing: border-box;
    display: block;
    width: 100%;
    margin: 0;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    border: 1px solid var(--field-border);
    border-radius: 0.5rem;
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 1rem;
    transition:
      border-color 200ms,
      box-shadow 200ms,
      opacity 200ms;
  }

  input::placeholder {
    color: var(--color-text-dim);
  }

  input:focus {
    outline: none;
  }

  input:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 0.5rem var(--color-background-dark),
      0 0 0 calc(0.5rem + 2px) var(--field-ring);
  }

  :host([size="sm"]) input {
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.625rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) input {
    padding: calc(0.75rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([disabled]) input {
    cursor: not-allowed;
    opacity: 0.5;
  }
`,_=class extends ai{constructor(){super();this.placeholder="";this.disabled=!1;this.value="";this.type="text";this.name="";this.required=!1;this.autocomplete="";this.onInput=e=>{this.applyField(e,"input")};this.onChange=e=>{this.applyField(e,"change")};this.onKeydown=e=>{if(e.key!=="Enter"||this.disabled)return;let r=this.internals.form;r!==null&&(e.preventDefault(),r.requestSubmit())};this.internals=G(this)}willUpdate(e){super.willUpdate(e),It(this.localName,this.type)}updated(e){super.updated(e);let r=this.field();O(this.internals,this.disabled?null:this.value),be(this.internals,r,this.required&&!this.disabled,this.value.length===0)}render(){let e=this.placeholder.length===0?p:this.placeholder,r=this.autocomplete.length===0?p:this.autocomplete;return c`<input
      type=${this.type}
      name=${this.name.length===0?p:this.name}
      .value=${this.value}
      placeholder=${e}
      autocomplete=${r}
      ?required=${this.required}
      ?disabled=${this.disabled}
      @input=${this.onInput}
      @change=${this.onChange}
      @keydown=${this.onKeydown}
    />`}field(){let e=this.shadowRoot?.querySelector("input");if(e instanceof HTMLInputElement)return e;throw new Error(`${l.textInputField} rendered no input`)}applyField(e,r){let i=e.currentTarget;if(i instanceof HTMLInputElement){if(e.stopPropagation(),this.disabled){i.value=this.value;return}this.value=i.value,this.dispatchEvent(new Event(r,{bubbles:!0,composed:!0}))}}};_.styles=[h(v),li],_.formAssociated=!0,_.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,reflect:!0,useDefault:!0})],_.prototype,"placeholder",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],_.prototype,"disabled",2),n([a({type:String})],_.prototype,"value",2),n([a({type:String,reflect:!0,useDefault:!0})],_.prototype,"type",2),n([a({type:String,reflect:!0})],_.prototype,"name",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],_.prototype,"required",2),n([a({type:String,reflect:!0})],_.prototype,"autocomplete",2),_=n([f(l.textInputField)],_);var di=Ve(w(S(b(u),{value:"neutral",reflect:!0}),"md"),"default"),ci=m`
  :host {
    display: block;
    width: 100%;
    --field-border: var(--color-border-dark);
    --field-ring: var(--color-border-dark);
  }

  :host([color="primary"]) {
    --field-border: color-mix(in srgb, var(--color-primary) 50%, transparent);
    --field-ring: var(--color-primary);
  }

  :host([color="success"]) {
    --field-border: color-mix(in srgb, var(--color-success) 50%, transparent);
    --field-ring: var(--color-success);
  }

  :host([color="info"]) {
    --field-border: color-mix(in srgb, var(--color-info) 50%, transparent);
    --field-ring: var(--color-info);
  }

  :host([color="warning"]) {
    --field-border: color-mix(in srgb, var(--color-warning) 50%, transparent);
    --field-ring: var(--color-warning);
  }

  :host([color="error"]) {
    --field-border: color-mix(in srgb, var(--color-danger) 50%, transparent);
    --field-ring: var(--color-danger);
  }

  :host([validation="error"]) {
    --field-border: var(--color-danger);
    --field-ring: var(--color-danger);
  }

  :host([validation="success"]) {
    --field-border: var(--color-success);
    --field-ring: var(--color-success);
  }

  textarea {
    box-sizing: border-box;
    display: block;
    width: 100%;
    min-height: 5rem;
    margin: 0;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    resize: vertical;
    border: 1px solid var(--field-border);
    border-radius: 0.5rem;
    background: var(--color-surface-dark);
    color: var(--color-text-1);
    font-family: inherit;
    font-size: 1rem;
    transition:
      border-color 200ms,
      box-shadow 200ms,
      opacity 200ms;
  }

  textarea::placeholder {
    color: var(--color-text-dim);
  }

  textarea:focus {
    outline: none;
  }

  textarea:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 0.5rem var(--color-background-dark),
      0 0 0 calc(0.5rem + 2px) var(--field-ring);
  }

  :host([size="sm"]) textarea {
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.625rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) textarea {
    padding: calc(0.75rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([disabled]) textarea {
    cursor: not-allowed;
    opacity: 0.5;
  }
`,D=class extends di{constructor(){super();this.placeholder="";this.rows=3;this.disabled=!1;this.value="";this.name="";this.required=!1;this.onInput=e=>{let r=this.readField(e);r!==null&&(this.value=r.value,this.dispatchEvent(new Event("input",{bubbles:!0,composed:!0})))};this.onChange=e=>{let r=this.readField(e);r!==null&&(this.value=r.value,this.dispatchEvent(new Event("change",{bubbles:!0,composed:!0})))};this.internals=G(this)}willUpdate(e){if(super.willUpdate(e),!Number.isInteger(this.rows)||this.rows<1)throw new Error(`${this.localName}: rows "${String(this.rows)}" must be an integer of at least 1.`)}updated(e){super.updated(e);let r=this.field();O(this.internals,this.disabled?null:this.value),be(this.internals,r,this.required&&!this.disabled,this.value.length===0)}render(){let e=this.placeholder.length===0?p:this.placeholder;return c`<textarea
      name=${this.name.length===0?p:this.name}
      .value=${this.value}
      .rows=${this.rows}
      placeholder=${e}
      ?required=${this.required}
      ?disabled=${this.disabled}
      @input=${this.onInput}
      @change=${this.onChange}
    ></textarea>`}field(){let e=this.shadowRoot?.querySelector("textarea");if(e instanceof HTMLTextAreaElement)return e;throw new Error(`${l.textarea} rendered no textarea`)}readField(e){let r=e.target;return r instanceof HTMLTextAreaElement?(e.stopPropagation(),this.disabled?(r.value=this.value,null):r):null}};D.styles=[h(v),ci],D.formAssociated=!0,D.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,reflect:!0,useDefault:!0})],D.prototype,"placeholder",2),n([a({type:Number,reflect:!0,useDefault:!0})],D.prototype,"rows",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],D.prototype,"disabled",2),n([a({type:String})],D.prototype,"value",2),n([a({type:String,reflect:!0})],D.prototype,"name",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],D.prototype,"required",2),D=n([f(l.textarea)],D);var ui=m`
  :host {
    display: block;
    font-family: inherit;
    font-size: 0.875rem;
    line-height: 1.25;
  }

  ol {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: calc(0.25rem * var(--otai-density, 1));
    margin: 0;
    padding: 0;
    list-style: none;
  }

  li {
    display: flex;
    align-items: center;
    gap: calc(0.25rem * var(--otai-density, 1));
  }

  a,
  span {
    border-radius: 0.375rem;
    padding: calc(0.125rem * var(--otai-density, 1))
      calc(0.375rem * var(--otai-density, 1));
    color: var(--color-text-dim);
  }

  a {
    text-decoration: none;
  }

  a:hover {
    background: var(--color-surface-lighter);
    color: var(--color-white);
  }

  a:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-primary);
  }

  span[aria-current="page"] {
    font-weight: 600;
    color: var(--color-white);
  }

  svg {
    width: 1rem;
    height: 1rem;
    flex-shrink: 0;
    fill: currentColor;
    color: var(--color-text-dim);
  }
`,le=class extends b(u){constructor(){super(...arguments);this.items=null}willUpdate(e){super.willUpdate(e),Qt(this.items)}render(){return c`<nav aria-label="Breadcrumb">
      <ol>
        ${this.crumbs()}
      </ol>
    </nav>`}crumbs(){let e=Qt(this.items),r=e.length-1;return e.map((i,s)=>this.crumb(i,s,s===r))}crumb(e,r,i){let s=r>0?pi():p;return i?c`<li>${s}<span aria-current="page">${e.label}</span></li>`:e.href!==void 0?c`<li>${s}<a href=${e.href}>${e.label}</a></li>`:c`<li>${s}<span>${e.label}</span></li>`}};le.styles=[h(v),ui],le.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({attribute:!1})],le.prototype,"items",2),le=n([f(l.breadcrumbs)],le);function pi(){return c`<svg viewBox="0 0 20 20" aria-hidden="true">
    <path
      fill-rule="evenodd"
      d="M8.22 5.22a.75.75 0 0 1 1.06 0l4.25 4.25a.75.75 0 0 1 0 1.06l-4.25 4.25a.75.75 0 0 1-1.06-1.06L11.94 10 8.22 6.28a.75.75 0 0 1 0-1.06Z"
      clip-rule="evenodd"
    ></path>
  </svg>`}function Qt(o){if(!Array.isArray(o))throw new Error(`${l.breadcrumbs} requires items`);return o.map((t,e)=>hi(t,e))}function hi(o,t){if(typeof o!="object"||o===null)throw new Error(`${l.breadcrumbs} items[${String(t)}] is not a crumb`);if(!("label"in o)||typeof o.label!="string"||o.label.length===0)throw new Error(`${l.breadcrumbs} items[${String(t)}] needs a label`);if(!("href"in o)||o.href===void 0)return{label:o.label};if(typeof o.href!="string"||o.href.length===0)throw new Error(`${l.breadcrumbs} items[${String(t)}] href must be a URL`);return{label:o.label,href:o.href}}var mi=m`
  :host {
    display: block;
    position: sticky;
    top: 0;
    z-index: 50;
    font-family: inherit;
    color: var(--color-text-1);
  }

  .bar {
    border-bottom: 1px solid var(--color-border-dark);
    background: color-mix(in srgb, var(--color-background-dark) 80%, transparent);
    backdrop-filter: blur(12px);
  }

  .inner {
    display: flex;
    align-items: center;
    justify-content: space-between;
    box-sizing: border-box;
    height: 4rem;
    max-width: 80rem;
    margin: 0 auto;
    padding: 0 calc(1rem * var(--otai-density, 1));
    gap: calc(1rem * var(--otai-density, 1));
  }

  .brand {
    display: flex;
    align-items: center;
    gap: calc(0.75rem * var(--otai-density, 1));
    min-width: 0;
  }

  img {
    width: 2.5rem;
    height: 2.5rem;
    object-fit: contain;
  }

  .wordmark {
    font-size: 1.125rem;
    font-weight: 700;
    letter-spacing: -0.025em;
    line-height: 1.25;
    background: linear-gradient(to right, var(--color-primary), #22d3ee);
    background-clip: text;
    color: transparent;
  }

  .links {
    display: none;
  }

  .cta {
    display: none;
    flex-shrink: 0;
  }

  .opener,
  .closer,
  .disclosure,
  .mobile-disclosure {
    margin: 0;
    border: 0;
    background: transparent;
    color: var(--color-text-2);
    font: inherit;
    cursor: pointer;
  }

  .opener,
  .closer {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    border-radius: 0.5rem;
    padding: calc(0.5rem * var(--otai-density, 1));
  }

  .opener:hover,
  .closer:hover,
  .disclosure:hover,
  .mobile-disclosure:hover,
  .link:hover,
  .child:hover,
  .mobile-link:hover {
    color: var(--color-text-1);
  }

  .opener:focus-visible,
  .closer:focus-visible,
  .disclosure:focus-visible,
  .mobile-disclosure:focus-visible,
  .link:focus-visible,
  .child:focus-visible,
  .mobile-link:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--color-primary);
  }

  .link,
  .disclosure {
    display: inline-flex;
    align-items: center;
    gap: calc(0.25rem * var(--otai-density, 1));
    border-radius: 0.5rem;
    padding: calc(0.25rem * var(--otai-density, 1))
      calc(0.5rem * var(--otai-density, 1));
    color: var(--color-text-2);
    font-size: 0.875rem;
    font-weight: 500;
    line-height: 1.25;
    text-decoration: none;
  }

  .link[aria-current="page"],
  .disclosure[aria-current="true"] {
    color: var(--color-text-1);
  }

  .menu {
    position: relative;
  }

  .panel {
    position: absolute;
    left: 0;
    z-index: 20;
    box-sizing: border-box;
    width: 14rem;
    margin-top: calc(0.5rem * var(--otai-density, 1));
    padding: calc(0.25rem * var(--otai-density, 1));
    border: 1px solid var(--color-border-dark);
    border-radius: 0.5rem;
    background: var(--color-surface-dark);
    box-shadow: 0 10px 15px rgb(0 0 0 / 15%);
  }

  .panel[hidden] {
    display: none;
  }

  .child {
    display: flex;
    border-radius: 0.5rem;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    color: var(--color-text-2);
    font-size: 0.875rem;
    font-weight: 500;
    text-decoration: none;
  }

  .child[aria-current="page"],
  .mobile-link[aria-current="page"],
  .mobile-disclosure[aria-current="true"] {
    background: color-mix(in srgb, var(--color-primary) 20%, transparent);
    color: var(--color-text-1);
  }

  .child:hover,
  .mobile-link:hover,
  .mobile-disclosure:hover {
    background: var(--color-surface-lighter);
  }

  svg {
    width: 1.5rem;
    height: 1.5rem;
    flex-shrink: 0;
    fill: none;
    stroke: currentColor;
  }

  .chevron {
    width: 1rem;
    height: 1rem;
    transition: transform 200ms;
  }

  [aria-expanded="true"] .chevron {
    transform: rotate(180deg);
  }

  dialog {
    width: 100%;
    max-width: none;
    height: 100%;
    max-height: none;
    margin: 0;
    padding: 0;
    border: 0;
    background: transparent;
  }

  dialog::backdrop {
    background: color-mix(in srgb, var(--color-background-dark) 95%, transparent);
    backdrop-filter: blur(12px);
  }

  .sheet {
    display: flex;
    flex-direction: column;
    box-sizing: border-box;
    height: 100%;
    border: 4px solid color-mix(in srgb, var(--color-primary) 30%, transparent);
    background: var(--color-surface-dark);
    box-shadow: 0 0 40px color-mix(in srgb, var(--color-primary) 30%, transparent);
  }

  .sheet-bar {
    display: flex;
    align-items: center;
    justify-content: space-between;
    box-sizing: border-box;
    height: 4rem;
    padding: 0 calc(1rem * var(--otai-density, 1));
    border-bottom: 1px solid color-mix(in srgb, var(--color-primary) 20%, transparent);
    background: var(--color-surface-lighter);
  }

  .mobile-nav {
    display: flex;
    flex: 1;
    flex-direction: column;
    gap: calc(0.25rem * var(--otai-density, 1));
    overflow-y: auto;
    padding: calc(1rem * var(--otai-density, 1));
  }

  .mobile-link,
  .mobile-disclosure {
    display: flex;
    align-items: center;
    justify-content: space-between;
    border-radius: 0.75rem;
    padding: calc(1rem * var(--otai-density, 1))
      calc(1.25rem * var(--otai-density, 1));
    color: var(--color-text-2);
    font-size: 1.125rem;
    font-weight: 500;
    text-decoration: none;
  }

  .mobile-children {
    display: flex;
    flex-direction: column;
    gap: calc(0.25rem * var(--otai-density, 1));
    margin-left: calc(1rem * var(--otai-density, 1));
    padding-left: calc(1rem * var(--otai-density, 1));
    border-left: 2px solid color-mix(in srgb, var(--color-primary) 30%, transparent);
  }

  .mobile-children[hidden] {
    display: none;
  }

  .mobile-cta {
    padding: calc(1rem * var(--otai-density, 1));
    border-top: 1px solid color-mix(in srgb, var(--color-primary) 20%, transparent);
  }

  @media (min-width: 40rem) {
    .inner {
      padding-inline: calc(1.5rem * var(--otai-density, 1));
    }
  }

  @media (min-width: 48rem) {
    .links {
      display: flex;
      flex: 1;
      justify-content: center;
      gap: calc(0.75rem * var(--otai-density, 1));
      min-width: 0;
    }

    .opener {
      display: none;
    }
  }

  @media (min-width: 64rem) {
    .inner {
      padding-inline: calc(2rem * var(--otai-density, 1));
    }

    .links {
      gap: calc(1.25rem * var(--otai-density, 1));
    }

    .cta {
      display: block;
    }
  }

  @media (min-width: 80rem) {
    .links {
      gap: calc(2rem * var(--otai-density, 1));
    }
  }
`,z=class extends b(u){constructor(){super(...arguments);this.ctaLabel=null;this.ctaUrl=null;this.logoUrl=null;this.links=null;this.openId=null;this.mobileOpen=!1;this.mobileSections=new Set;this.onOpenMobile=()=>{this.openId=null,this.mobileOpen=!0};this.onCloseMobile=()=>{this.mobileOpen=!1,this.mobileSections=new Set};this.onDialogClose=()=>{this.mobileOpen&&(this.mobileOpen=!1,this.mobileSections=new Set)};this.onDialogClick=e=>{e.target===e.currentTarget&&this.onCloseMobile()};this.onDesktopToggle=e=>{let r=tr(e.currentTarget);r!==null&&(this.openId=this.openId===r?null:r)};this.onMobileToggle=e=>{let r=tr(e.currentTarget);if(r===null)return;let i=new Set(this.mobileSections);i.has(r)?i.delete(r):i.add(r),this.mobileSections=i};this.onPointerDown=e=>{if(this.openId===null)return;let r=this.openId;e.composedPath().some(s=>s instanceof HTMLElement&&s.dataset.navMenu===r)||(this.openId=null)};this.onPopState=()=>{this.requestUpdate()}}connectedCallback(){super.connectedCallback(),document.addEventListener("pointerdown",this.onPointerDown),window.addEventListener("popstate",this.onPopState)}disconnectedCallback(){document.removeEventListener("pointerdown",this.onPointerDown),window.removeEventListener("popstate",this.onPopState),super.disconnectedCallback()}willUpdate(e){super.willUpdate(e);let r=ir(this.links);Be(this.ctaLabel,"cta-label"),Be(this.ctaUrl,"cta-url"),or(this.logoUrl),this.openId!==null&&!r.some(i=>i.id===this.openId)&&(this.openId=null)}updated(){let e=this.dialogElement();if(e!==null){if(this.mobileOpen&&!e.open){e.showModal();return}!this.mobileOpen&&e.open&&e.close()}}render(){let e=ir(this.links),r=Be(this.ctaLabel,"cta-label"),i=Be(this.ctaUrl,"cta-url"),s=window.location.pathname;return c`<header class="bar">
        <div class="inner">
          ${this.brand(!0)}
          <nav class="links" aria-label="Primary">${this.desktopItems(e,s)}</nav>
          <div class="cta">${Jt(r,i,!1)}</div>
          <button class="opener" type="button" aria-label="Open menu" @click=${this.onOpenMobile}>
            ${fi()}
          </button>
        </div>
      </header>
      <dialog aria-label="Menu" @click=${this.onDialogClick} @close=${this.onDialogClose}>
        <div class="sheet">
          <div class="sheet-bar">
            ${this.brand(!1)}
            <button class="closer" type="button" aria-label="Close menu" @click=${this.onCloseMobile}>
              ${vi()}
            </button>
          </div>
          <nav class="mobile-nav" aria-label="Primary">
            ${this.mobileItems(e,s)}
          </nav>
          <div class="mobile-cta">${Jt(r,i,!0)}</div>
        </div>
      </dialog>`}brand(e){let r=or(this.logoUrl),i=r.length===0?p:c`<img src=${r} alt="Company logo" />`;return e?c`<div class="brand">${i}<span class="wordmark"><slot name="brand"></slot></span></div>`:c`<div class="brand">${i}</div>`}desktopItems(e,r){return e.map(i=>this.desktopItem(i,r))}desktopItem(e,r){return Xt(e)?this.desktopMenu(e,r):c`<a class="link" href=${e.url} aria-current=${Ue(r,e.url)}
      >${e.label}</a
    >`}desktopMenu(e,r){let i=this.openId===e.id,s=e.children.some(d=>st(r,d.url));return c`<div class="menu" data-nav-menu=${e.id}>
      <button
        class="disclosure"
        type="button"
        aria-expanded=${i?"true":"false"}
        aria-controls=${er(e.id)}
        aria-current=${s?"true":p}
        @click=${this.onDesktopToggle}
        data-id=${e.id}
      >
        ${e.label} ${rr()}
      </button>
      <div class="panel" id=${er(e.id)} ?hidden=${!i}>
        ${this.childLinks(e.children,r)}
      </div>
    </div>`}childLinks(e,r){return e.map(i=>c`<a class="child" href=${i.url} aria-current=${Ue(r,i.url)}
          >${i.label}</a
        >`)}mobileItems(e,r){return e.map(i=>this.mobileItem(i,r))}mobileItem(e,r){return Xt(e)?this.mobileMenu(e,r):c`<a
      class="mobile-link"
      href=${e.url}
      aria-current=${Ue(r,e.url)}
      @click=${this.onCloseMobile}
      >${e.label}</a
    >`}mobileMenu(e,r){let i=this.mobileSections.has(e.id),s=e.children.some(d=>st(r,d.url));return c`<div>
      <button
        class="mobile-disclosure"
        type="button"
        aria-expanded=${i?"true":"false"}
        aria-current=${s?"true":p}
        data-id=${e.id}
        @click=${this.onMobileToggle}
      >
        <span>${e.label}</span>
        ${rr()}
      </button>
      <div class="mobile-children" ?hidden=${!i}>${this.mobileChildren(e.children,r)}</div>
    </div>`}mobileChildren(e,r){return e.map(i=>c`<a
          class="mobile-link"
          href=${i.url}
          aria-current=${Ue(r,i.url)}
          @click=${this.onCloseMobile}
          >${i.label}</a
        >`)}dialogElement(){let e=this.shadowRoot?.querySelector("dialog");return e instanceof HTMLDialogElement?e:null}};z.styles=[h(v),mi],z.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,attribute:"cta-label"})],z.prototype,"ctaLabel",2),n([a({type:String,attribute:"cta-url"})],z.prototype,"ctaUrl",2),n([a({type:String,attribute:"logo-url"})],z.prototype,"logoUrl",2),n([a({attribute:!1})],z.prototype,"links",2),n([T()],z.prototype,"openId",2),n([T()],z.prototype,"mobileOpen",2),n([T()],z.prototype,"mobileSections",2),z=n([f(l.navBar)],z);function Jt(o,t,e){let r=document.createElement(l.button);return r.setAttribute("href",t),r.setAttribute("variant","soft"),r.setAttribute("color","primary"),r.setAttribute("size",e?"lg":"md"),e&&r.setAttribute("block",""),r.textContent=o,c`${r}`}function Ue(o,t){return st(o,t)?"page":p}function st(o,t){if(o===t)return!0;let e=t.endsWith("/")?t:`${t}/`;return o.startsWith(e)}function Xt(o){return o.children!==void 0}function er(o){return`nav-menu-${o}`}function tr(o){if(!(o instanceof HTMLElement))return null;let t=o.dataset.id;return t===void 0||t.length===0?null:t}function rr(){return c`<svg class="chevron" viewBox="0 0 24 24" aria-hidden="true">
    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="m6 9 6 6 6-6"></path>
  </svg>`}function fi(){return c`<svg viewBox="0 0 24 24" aria-hidden="true">
    <path
      stroke-linecap="round"
      stroke-linejoin="round"
      stroke-width="1.5"
      d="M3.75 6.75h16.5M3.75 12h16.5m-16.5 5.25h16.5"
    ></path>
  </svg>`}function vi(){return c`<svg viewBox="0 0 24 24" aria-hidden="true">
    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M6 18 18 6M6 6l12 12"></path>
  </svg>`}function or(o){if(o===null)throw new Error(`${l.navBar} requires logo-url`);return o}function Be(o,t){if(o===null||o.length===0)throw new Error(`${l.navBar} requires ${t}`);return o}function ir(o){if(!Array.isArray(o))throw new Error(`${l.navBar} requires links`);let t=o.map((r,i)=>bi(r,i)),e=new Set;for(let r of t){if(e.has(r.id))throw new Error(`${l.navBar} duplicate link id "${r.id}"`);e.add(r.id)}return t}function bi(o,t){let e=xi(o,t),r=nr(e,"id",t),i=nr(e,"label",t),s=Ce(e,"url"),d=Ce(e,"children"),g=s!==void 0;if(g===(d!==void 0))throw new Error(`${l.navBar} links[${String(t)}] needs a url or children`);if(g){if(typeof s!="string"||s.length===0)throw new Error(`${l.navBar} links[${String(t)}] url must be a URL`);return{id:r,label:i,url:s}}return{id:r,label:i,children:gi(d,t)}}function gi(o,t){if(!Array.isArray(o)||o.length===0)throw new Error(`${l.navBar} links[${String(t)}] needs children`);return o.map((e,r)=>yi(e,t,r))}function yi(o,t,e){if(typeof o!="object"||o===null)throw new Error(`${l.navBar} links[${String(t)}].children[${String(e)}] is not a link`);let r=Ce(o,"label"),i=Ce(o,"url");if(typeof r!="string"||r.length===0)throw new Error(`${l.navBar} links[${String(t)}].children[${String(e)}] needs a label`);if(typeof i!="string"||i.length===0)throw new Error(`${l.navBar} links[${String(t)}].children[${String(e)}] url must be a URL`);return{label:r,url:i}}function xi(o,t){if(typeof o!="object"||o===null)throw new Error(`${l.navBar} links[${String(t)}] is not a link`);return o}function nr(o,t,e){let r=Ce(o,t);if(typeof r!="string"||r.length===0)throw new Error(`${l.navBar} links[${String(e)}] needs ${t}`);return r}function Ce(o,t){return Object.hasOwn(o,t)?Reflect.get(o,t):void 0}var sr=["underline","pill"];var wi=w(S(b(u),{value:"primary",reflect:!1}),"md"),Si=m`
  :host {
    display: block;
    font-family: inherit;
    color: var(--color-text-1);
  }

  .shell {
    display: block;
  }

  :host([vertical]) .shell {
    display: flex;
    align-items: flex-start;
    gap: 1rem;
  }

  .list {
    display: flex;
    gap: calc(0.25rem * var(--otai-density, 1));
    border-bottom: 1px solid var(--color-border-dark);
  }

  :host([vertical]) .list {
    flex-direction: column;
    border-bottom: 0;
    border-right: 1px solid var(--color-border-dark);
  }

  :host([tab-style="pill"]) .list {
    border: 0;
    padding: calc(0.25rem * var(--otai-density, 1));
    border-radius: var(--radius-xl, 1rem);
    background: var(--color-surface-dark);
  }

  button {
    margin: 0;
    padding: calc(0.5rem * var(--otai-density, 1))
      calc(1rem * var(--otai-density, 1));
    border: 0;
    border-bottom: 2px solid transparent;
    background: transparent;
    color: var(--color-text-dim);
    font: inherit;
    font-size: 1rem;
    font-weight: 500;
    line-height: 1.25;
    cursor: pointer;
    transition:
      background-color 200ms,
      border-color 200ms,
      color 200ms;
  }

  :host([vertical]) button {
    border-bottom: 0;
    border-right: 2px solid transparent;
  }

  button:hover {
    color: var(--color-text-1);
  }

  button[aria-selected="true"] {
    color: var(--ui-ink);
    border-bottom-color: currentColor;
  }

  :host([vertical]) button[aria-selected="true"] {
    border-bottom-color: transparent;
    border-right-color: currentColor;
  }

  :host([tab-style="pill"]) button {
    border: 0;
    border-radius: 0.5rem;
  }

  :host([tab-style="pill"]) button:hover,
  :host([tab-style="pill"]) button[aria-selected="true"] {
    background: var(--color-surface-lighter);
  }

  button:focus-visible {
    outline: none;
    box-shadow:
      0 0 0 2px var(--color-background-dark),
      0 0 0 4px var(--ui-ring);
  }

  :host([size="sm"]) button {
    padding: calc(0.375rem * var(--otai-density, 1))
      calc(0.75rem * var(--otai-density, 1));
    font-size: 0.875rem;
  }

  :host([size="lg"]) button {
    padding: calc(0.625rem * var(--otai-density, 1))
      calc(1.25rem * var(--otai-density, 1));
    font-size: 1.125rem;
  }

  :host([vertical]) .panels {
    flex: 1;
    min-width: 0;
  }

  .panel {
    margin-top: calc(1rem * var(--otai-density, 1));
  }

  :host([vertical]) .panel {
    margin-top: 0;
  }

  .panel[hidden] {
    display: none;
  }
`,j=class extends wi{constructor(){super(...arguments);this.tabStyle="underline";this.vertical=!1;this.value=0;this.tabs=null;this.focusIndex=null;this.onClick=e=>{let r=dr(e.currentTarget);r!==null&&this.select(r,!1)};this.onKeydown=e=>{let r=dr(e.currentTarget),i=this.tabs;if(r===null||i===null)return;let s=$i(r,i.length,e.key,this.vertical);s!==null&&(e.preventDefault(),this.select(s,!0))}}willUpdate(e){super.willUpdate(e),k(this.localName,"tab-style",this.tabStyle,sr);let r=cr(this.tabs);Ei(this.value,r.length)}updated(){let e=this.focusIndex;if(e===null)return;this.focusIndex=null;let r=this.shadowRoot?.querySelector(`button[data-index="${String(e)}"]`);r instanceof HTMLButtonElement&&r.focus()}render(){let e=cr(this.tabs);return c`<div class="shell">
      <div
        class="list"
        role="tablist"
        aria-label="Tabs"
        aria-orientation=${this.orientation()}
      >
        ${this.triggers(e)}
      </div>
      <div class="panels">${this.panels(e)}</div>
    </div>`}orientation(){return this.vertical?"vertical":"horizontal"}triggers(e){return e.map((r,i)=>this.trigger(r,i))}panels(e){return e.map((r,i)=>this.panel(i))}trigger(e,r){let i=r===this.value;return c`<button
      type="button"
      role="tab"
      id=${ar(r)}
      data-index=${r}
      aria-selected=${i?"true":"false"}
      aria-controls=${lr(r)}
      tabindex=${i?"0":"-1"}
      @click=${this.onClick}
      @keydown=${this.onKeydown}
    >
      ${e}
    </button>`}panel(e){let r=e===this.value;return c`<div
      class="panel"
      role="tabpanel"
      id=${lr(e)}
      aria-labelledby=${ar(e)}
      ?hidden=${!r}
      tabindex=${r?"0":p}
    >
      <slot name=${`tab-${String(e)}`}></slot>
    </div>`}select(e,r){if(e===this.value)return;this.value=e,r&&(this.focusIndex=e);let i={value:e};this.dispatchEvent(new CustomEvent(l.tabs,{detail:i,bubbles:!0,composed:!0}))}};j.styles=[h(C),h(v),Si],j.shadowRootOptions={...u.shadowRootOptions,delegatesFocus:!0},n([a({type:String,reflect:!0,attribute:"tab-style",useDefault:!0})],j.prototype,"tabStyle",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],j.prototype,"vertical",2),n([a({type:Number,reflect:!0,useDefault:!0})],j.prototype,"value",2),n([a({attribute:!1})],j.prototype,"tabs",2),j=n([f(l.tabs)],j);function ar(o){return`tab-${String(o)}`}function lr(o){return`panel-${String(o)}`}function dr(o){if(!(o instanceof HTMLButtonElement))return null;let t=o.dataset.index;if(t===void 0)return null;let e=Number(t);return Number.isInteger(e)?e:null}function $i(o,t,e,r){let i=r?"ArrowDown":"ArrowRight",s=r?"ArrowUp":"ArrowLeft";return e===i?(o+1)%t:e===s?(o-1+t)%t:e==="Home"?0:e==="End"?t-1:null}function cr(o){if(!Array.isArray(o)||o.length===0)throw new Error(`${l.tabs} requires tabs`);return o.map((t,e)=>ki(t,e))}function ki(o,t){if(typeof o!="string"||o.length===0)throw new Error(`${l.tabs} tabs[${String(t)}] needs a label`);return o}function Ei(o,t){if(!(Number.isInteger(o)&&o>=0&&o<t))throw new Error(`${l.tabs} value "${String(o)}" is not a tab index.`)}var ur=["left","center","right"];var Ti=m`
  :host {
    box-sizing: border-box;
    display: block;
    min-width: 0;
    padding: calc(0.875rem * var(--otai-density, 1))
      calc(1.5rem * var(--otai-density, 1));
    color: var(--color-text-dim);
    font-weight: 400;
    text-align: left;
  }

  :host([align="center"]) {
    text-align: center;
  }

  :host([align="right"]) {
    text-align: right;
  }

  :host([header]) {
    color: var(--color-text-1);
    font-weight: 600;
  }
`,Q=class extends b(u){constructor(){super(...arguments);this.header=!1;this.align="left"}willUpdate(e){super.willUpdate(e),k(this.localName,"align",this.align,ur),this.role=this.header?"columnheader":"cell"}render(){return c`<slot></slot>`}};Q.styles=[h(v),Ti],n([a({type:Boolean,reflect:!0,useDefault:!0})],Q.prototype,"header",2),n([a({type:String,reflect:!0,useDefault:!0})],Q.prototype,"align",2),Q=n([f(l.cell)],Q);var Ci=m`
  :host {
    box-sizing: border-box;
    display: grid;
    grid-column: 1 / -1;
    grid-template-columns: subgrid;
    transition:
      background-color 200ms ease,
      box-shadow 200ms ease;
  }

  :host([bordered]:not(:last-child)) {
    border-bottom: 1px solid var(--color-border-dark);
  }

  :host([striped]:not([bordered]):nth-child(even)) {
    background: color-mix(
      in srgb,
      var(--color-surface-lighter) 20%,
      transparent
    );
  }

  :host([striped][bordered]:nth-child(odd)) {
    background: var(--color-surface-dark);
  }

  :host([striped][bordered]:nth-child(even)) {
    background: color-mix(
      in srgb,
      var(--color-surface-lighter) 35%,
      transparent
    );
  }

  :host([hover-effect]:hover) {
    background: color-mix(in srgb, var(--color-primary) 15%, transparent);
    box-shadow: var(--shadow-sm);
  }

  slot {
    display: contents;
  }
`,q=class extends b(u){constructor(){super(...arguments);this.striped=!1;this.bordered=!1;this.hoverEffect=!1}willUpdate(e){super.willUpdate(e),this.role="row"}render(){return c`<slot></slot>`}};q.styles=[h(v),Ci],n([a({type:Boolean,reflect:!0,useDefault:!0})],q.prototype,"striped",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],q.prototype,"bordered",2),n([a({type:Boolean,reflect:!0,useDefault:!0,attribute:"hover-effect"})],q.prototype,"hoverEffect",2),q=n([f(l.row)],q);var pr=["full","stretch","auto"];var Ai=Pe(b(u),"sm"),Li=m`
  :host {
    box-sizing: border-box;
    display: block;
    width: 100%;
    overflow-x: auto;
    color: var(--color-text-dim);
    font-family: inherit;
    font-size: 0.875rem;
    line-height: 1.25;
  }

  :host([width="auto"]) {
    display: inline-block;
    width: auto;
  }

  :host([bordered]) {
    border-style: solid;
    border-width: 1px;
    border-color: var(--color-border-dark);
    border-radius: var(--radius-xl, 1rem);
    background: var(--color-surface-dark);
    box-shadow: var(--shadow-sm);
  }

  :host([bordered][elevation="none"]) {
    box-shadow: none;
  }

  :host([bordered][elevation="md"]) {
    box-shadow: var(--shadow-md);
  }

  :host([bordered][elevation="lg"]) {
    box-shadow: var(--shadow-lg);
  }

  .frame {
    display: grid;
    grid-template-columns: repeat(var(--otai-cols, 1), minmax(0, 1fr));
    min-width: 100%;
  }

  :host([width="auto"]) .frame {
    width: max-content;
    min-width: max-content;
    grid-template-columns: repeat(var(--otai-cols, 1), max-content);
  }

  slot {
    display: contents;
  }
`,J=class extends Ai{constructor(){super(...arguments);this.bordered=!1;this.striped=!1;this.hoverEffect=!1;this.width="full";this.onSlotChange=()=>{this.paintRows()}}willUpdate(e){super.willUpdate(e),k(this.localName,"width",this.width,pr),this.paintRows()}render(){return c`<div class="frame" role="table">
      <slot @slotchange=${this.onSlotChange}></slot>
    </div>`}paintRows(){this.style.setProperty("--otai-cols",String(this.columnCount()));for(let e of this.children)e instanceof q&&(e.striped=this.striped,e.bordered=this.bordered,e.hoverEffect=this.hoverEffect)}columnCount(){let e=0;for(let r of this.children){if(!(r instanceof q))continue;let i=0;for(let s of r.children)s instanceof Q&&(i+=1);i>e&&(e=i)}return e===0?1:e}};J.styles=[h(v),Li],n([a({type:Boolean,reflect:!0,useDefault:!0})],J.prototype,"bordered",2),n([a({type:Boolean,reflect:!0,useDefault:!0})],J.prototype,"striped",2),n([a({type:Boolean,reflect:!0,useDefault:!0,attribute:"hover-effect"})],J.prototype,"hoverEffect",2),n([a({type:String,reflect:!0,useDefault:!0})],J.prototype,"width",2),J=n([f(l.table)],J);export{re as OtaiAccordion,P as OtaiAccordionItem,oe as OtaiAlert,ve as OtaiBadge,le as OtaiBreadcrumbs,A as OtaiButton,se as OtaiCard,Q as OtaiCell,B as OtaiCheckboxField,N as OtaiInputList,F as OtaiLink,U as OtaiModal,H as OtaiModalTrigger,z as OtaiNavBar,Z as OtaiRadioGroup,R as OtaiRadioGroupOption,q as OtaiRow,K as OtaiSectionCard,Y as OtaiSegmentedControl,M as OtaiSelect,V as OtaiSelectField,pe as OtaiSpinner,J as OtaiTable,j as OtaiTabs,_ as OtaiTextInputField,D as OtaiTextarea,he as OtaiTooltip,kt as elementPrefix,l as tags};
/*! Bundled license information:

@lit/reactive-element/css-tag.js:
  (**
   * @license
   * Copyright 2019 Google LLC
   * SPDX-License-Identifier: BSD-3-Clause
   *)

@lit/reactive-element/reactive-element.js:
lit-html/lit-html.js:
lit-element/lit-element.js:
@lit/reactive-element/decorators/custom-element.js:
@lit/reactive-element/decorators/property.js:
@lit/reactive-element/decorators/state.js:
@lit/reactive-element/decorators/event-options.js:
@lit/reactive-element/decorators/base.js:
@lit/reactive-element/decorators/query.js:
@lit/reactive-element/decorators/query-all.js:
@lit/reactive-element/decorators/query-async.js:
@lit/reactive-element/decorators/query-assigned-nodes.js:
lit-html/directive.js:
  (**
   * @license
   * Copyright 2017 Google LLC
   * SPDX-License-Identifier: BSD-3-Clause
   *)

lit-html/is-server.js:
  (**
   * @license
   * Copyright 2022 Google LLC
   * SPDX-License-Identifier: BSD-3-Clause
   *)

@lit/reactive-element/decorators/query-assigned-elements.js:
  (**
   * @license
   * Copyright 2021 Google LLC
   * SPDX-License-Identifier: BSD-3-Clause
   *)

lit-html/directives/style-map.js:
  (**
   * @license
   * Copyright 2018 Google LLC
   * SPDX-License-Identifier: BSD-3-Clause
   *)
*/
