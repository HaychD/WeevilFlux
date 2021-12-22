using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeevilFlux
{
    public static class Garden
    {

        public static string ToReadableString(string val)
            => string.Format("{0:n0}", Convert.ToInt64(val));

        private static int getGrowTime(int _growTime)
            => _growTime * 250 / (150 + 100);

        private static int getCycleTime(int _cycleTime)
            => _cycleTime * 150 / (50 + 100);

        public static string PlantStatePerishable(int age, int growTime, int cycleTime)
        {
            int perishTime = growTime + cycleTime - 2;
            if (age < getGrowTime(growTime))
                return $"GROWING {(100 * age / getGrowTime(growTime))}% DONE";
            else if (age >= getGrowTime(growTime) && age < perishTime * 0.8)
                return "HARVESTABLE";
            else if (age >= perishTime * 0.8 && age < perishTime)
                return "NEARLY PERISHED";
            else
                return "PERISHED";
        }

        public static string PlantStateNonPerishable(int age, int growTime, int cycleTime)
        {
            if (age < getGrowTime(growTime))
                return $"GROWING {(100 * age / getGrowTime(growTime))}% DONE";
            else if (age >= getGrowTime(growTime) && age < getGrowTime(growTime) + getCycleTime(cycleTime))
                return $"FRUITING {(100 * (age - getGrowTime(growTime)) / getCycleTime(cycleTime))}% DONE";
            else
                return "HARVESTABLE";
        }

    }
}
