FROM jenkins/jenkins:lts
USER root
RUN apt-get update && apt-get install -y libicu-dev wget \
 && wget -O /tmp/dotnet-install.sh https://dot.net/v1/dotnet-install.sh \
 && bash /tmp/dotnet-install.sh --channel 10.0 --install-dir /usr/share/dotnet \
 && ln -sf /usr/share/dotnet/dotnet /usr/bin/dotnet \
 && rm /tmp/dotnet-install.sh
USER jenkins