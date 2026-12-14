using System.Linq;

namespace util;

public class Video
{
    /// <summary>
    /// Get the combined result of global video disable and database video disable
    /// </summary>
    public static bool GetDisableVideo(string mapObjectHash)
    {
        bool mapDisableVideo = GetDbDisableVideo(mapObjectHash);
        bool globalVideoDisable = (bool)SettingsManager.Instance.Settings.DisableVideoGlobal;
        bool disableVideo = mapDisableVideo || globalVideoDisable;

        return disableVideo;
    }

    public static bool GetDbDisableVideo(string mapObjectHash)
    {
        Map mapRow = DatabaseService.Connection.Table<Map>().FirstOrDefault<Map>(row => row.ObjectHash == mapObjectHash);
        bool mapDisableVideo = mapRow != null && mapRow.DisableVideo;

        return mapDisableVideo;
    }
}
