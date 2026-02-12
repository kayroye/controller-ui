using System;
using System.Diagnostics;
using controller_ui.Models;

namespace controller_ui.Services
{
    public sealed class LauncherService
    {
        public (bool Success, string? Error) Launch(TileItem tile)
        {
            if (string.IsNullOrWhiteSpace(tile.LaunchTarget))
            {
                return (false, "No launch target configured.");
            }

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = tile.LaunchTarget,
                    UseShellExecute = true
                };
                Process.Start(psi);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
