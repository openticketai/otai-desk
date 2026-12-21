FROM docker:27.5.1-cli
RUN apk add --no-cache socat
COPY serve.sh request.sh run-update.sh /opt/otai-desk-updater/
ENTRYPOINT ["/bin/sh", "/opt/otai-desk-updater/serve.sh"]
