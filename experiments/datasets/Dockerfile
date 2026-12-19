# The loader of the data sets of the benchmark inputs: the tools that download, check and
# unpack an archive, and sqlcmd. It is the image of the judges' SQL Server, so that sqlcmd is
# the server's own; no server is started in it.
FROM mcr.microsoft.com/mssql/server:2022-CU27-GDR1-ubuntu-22.04@sha256:cf8f0ab2ebe61feec2eed2629061a07d247f791c2a8ddda74a4ac9f06a291718
USER root
RUN apt-get update && \
    apt-get install -y --no-install-recommends ca-certificates curl zstd unzip p7zip-full python3 && \
    rm -rf /var/lib/apt/lists/*
COPY . /opt/datasets/
RUN find /opt/datasets -type f \( -name '*.sh' -o -name '*.py' -o -name '*.tsv' -o -name '*.json' \) -exec sed -i 's/\r$//' {} + && \
    chmod +x /opt/datasets/load-in-container.sh
ENTRYPOINT ["/opt/datasets/load-in-container.sh"]
