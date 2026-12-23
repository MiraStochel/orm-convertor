# The .NET judge, run by ../container.sh through the service judge-dotnet of ../compose.yml.
# One pinned SDK image builds the judge and runs it: a reply is compiled against the packages
# that Judge/packages.lock.json pins, which the restore takes in locked mode.
FROM mcr.microsoft.com/dotnet/sdk:10.0.402@sha256:747cbade5bfd918a175ac32f8f1d931edec2c7d0d5397a3de72eaef1ac1f66d2

ENV DOTNET_NOLOGO=1 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    DOTNET_CLI_HOME=/tmp \
    HOME=/tmp \
    JUDGE_IN_CONTAINER=1

WORKDIR /src
COPY Judge/Judge.csproj Judge/packages.lock.json Judge/
RUN dotnet restore Judge/Judge.csproj --locked-mode
COPY Judge/ Judge/
RUN dotnet build Judge/Judge.csproj --configuration Release --no-restore --nologo --output /judge \
    && chmod -R a+rX /judge

WORKDIR /experiments
ENTRYPOINT ["dotnet", "/judge/Judge.dll"]
