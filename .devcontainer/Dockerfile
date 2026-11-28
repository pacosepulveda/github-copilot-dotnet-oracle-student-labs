FROM mcr.microsoft.com/dotnet/sdk:10.0

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       git curl ca-certificates openssl procps sudo openssh-server \
    && rm -rf /var/lib/apt/lists/* \
    && if id ubuntu >/dev/null 2>&1; then \
         groupmod -n vscode ubuntu \
         && usermod -l vscode -d /home/vscode -m -s /bin/bash ubuntu; \
       else \
         useradd -m -u 1000 -U -s /bin/bash vscode; \
       fi \
    && echo 'vscode ALL=(root) NOPASSWD:ALL' > /etc/sudoers.d/vscode \
    && chmod 0440 /etc/sudoers.d/vscode

USER vscode
