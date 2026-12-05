using System;
using System.Collections.Generic;

namespace CG_Dashboard
{
    public static class SLCGPersonnelHelper
    {
        // 8 SLCG Personnel Types
        public static readonly string[] AllSLCGTypes = new string[]
        {
            "OCGN",
            "SCGN",
            "OCGNV",
            "SCGNV",
            "OCGNR",
            "SCGNR",
            "OCGNVR",
            "SCGNVR"
        };

        // Availability Statuses
        public const string StatusOnStation = "ON STATION";
        public const string StatusOutOfStation = "OUT OF STATION";

        public static readonly string[] AllAvailabilityStatuses = new string[]
        {
            StatusOnStation,
            StatusOutOfStation
        };

        /// <summary>
        /// Identifies if an SLCG personnel type represents an Officer.
        /// An Officer type contains the letter sequence "OCGN" (case-insensitive).
        /// </summary>
        public static bool IsOfficer(string slcgType)
        {
            if (string.IsNullOrWhiteSpace(slcgType)) return false;
            return slcgType.IndexOf("OCGN", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Identifies if an SLCG personnel type represents a Sailor.
        /// All types that do not contain "OCGN" are Sailors.
        /// </summary>
        public static bool IsSailor(string slcgType)
        {
            return !IsOfficer(slcgType);
        }

        /// <summary>
        /// Returns "Officer" or "Sailor" based on the SLCG Type.
        /// </summary>
        public static string GetPersonType(string slcgType)
        {
            return IsOfficer(slcgType) ? "Officer" : "Sailor";
        }

        /// <summary>
        /// Converts height in cm to feet, rounded to 1 decimal place.
        /// Formula: Feet = cm / 30.48
        /// </summary>
        public static float ConvertCmToFeet(float cm)
        {
            return (float)Math.Round(cm / 30.48, 1);
        }

        /// <summary>
        /// Formats height from database value into feet with 1 decimal place for UI display.
        /// Handles existing cm values (> 20) by converting them to feet,
        /// and values already in feet (<= 20) by formatting with 1 decimal place.
        /// </summary>
        public static string FormatHeightForDisplay(object dbVal)
        {
            if (dbVal == null || dbVal == DBNull.Value) return "";
            string str = dbVal.ToString().Trim();
            if (string.IsNullOrEmpty(str)) return "";

            if (float.TryParse(str, out float h))
            {
                if (h <= 0) return "";
                if (h > 20f)
                {
                    // Stored in cm, convert to feet
                    return ConvertCmToFeet(h).ToString("0.0");
                }
                else
                {
                    // Stored in feet
                    return Math.Round(h, 1).ToString("0.0");
                }
            }
            return str;
        }

        /// <summary>
        /// Parses user input for height into a float suitable for saving.
        /// If input > 20 (user entered cm), converts to feet.
        /// Always returns feet with 1 decimal place.
        /// </summary>
        public static float? ParseHeightInputForDb(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            if (float.TryParse(input.Trim(), out float val))
            {
                if (val <= 0) return null;
                if (val > 20f)
                {
                    return ConvertCmToFeet(val);
                }
                return (float)Math.Round(val, 1);
            }
            return null;
        }
    }
}

