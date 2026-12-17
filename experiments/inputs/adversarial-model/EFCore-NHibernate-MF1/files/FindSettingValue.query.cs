public void FindSettingValue()
{
    var q = ctx.Settings
        .Where(s => s.Key == key)
        .Select(s => new { s.Key, s.Value })
        .ToList();
}
