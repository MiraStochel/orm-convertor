namespace ORMConvertorAPI.Dtos;

/// <summary>
/// Files to pack into a ZIP archive, named by the client (decision 033). The endpoint
/// packs them verbatim and translates nothing; packing lives on the server because the
/// frontend takes no dependency that would need a package manager (decision 032).
/// </summary>
/// <param name="Files">The files of the archive, in the order they are packed.</param>
internal record ArchiveRequest(List<ArchiveFile> Files);

/// <summary>One file of the archive.</summary>
/// <param name="Name">The name of the entry: a path relative to the directory the archive
/// is unpacked into, with no leading separator, no <c>..</c> segment and no character a file
/// name cannot carry (decision 199). Any other name refuses the whole request.</param>
/// <param name="Content">The text of the file, packed as it is.</param>
internal record ArchiveFile(string Name, string Content);
