using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Newtonsoft;
using Newtonsoft.Json;

namespace WeevilFlux
{
    public static class WeevilDefinition
    {

		private class WeevilStructure
		{
			public int HeadType { get; set; }
			public int HeadColor { get; set; }
			public int BodyType { get; set; }
			public int BodyColor { get; set; }
			public int EyeType { get; set; }
			public int EyeColor { get; set; }
			public int Lids { get; set; }
			public int AntennaType { get; set; }
			public int AntennaColor { get; set; }
			public int LegsType { get; set; }
			public int LegsColor { get; set; }

			public WeevilStructure(int _headtype, int _headcolor, int _bodytype, int _bodycolor, int _eyetype, int _eyecolor,
				int _lids, int _antennatype, int _antennacolor, int _legstype, int _legscolor)
            {
				this.HeadType = _headtype;
				this.HeadColor = _headcolor;
				this.BodyType = _bodytype;
				this.BodyColor = _bodycolor;
				this.EyeType = _eyetype;
				this.EyeColor = _eyecolor;
				this.Lids = _lids;
				this.AntennaType = _antennatype;
				this.AntennaColor = _antennacolor;
				this.LegsType = _legstype;
				this.LegsColor = _legscolor;
            }
		}

		private static int[] clrs1 = new int[] { 10027008, 43520, 153, 10057472, 8913032, 11198463, 26367, 16750848, 13421568, 61166, 13369548, 16777215, 16766429, 11206400, 16763904, 15658496, 16745604, 2631720, 10066329, 16777145, 15597568, 26112, 1184274, 12733185, 16736768, 16425579, 16767167, 7620096, 16771473, 6394113, 8899328, 14548127, 62720, 11993014, 25670, 110971, 61093, 7011535, 25219, 50886, 10289151, 2797311, 3014772, 5243334, 8334079, 14138879, 16729855, 16756735, 11338573, 15597672, 15952037, 16757203 };
		private static int[] clrs2 = new int[] { 52224, 4474077, 15610675, 13421568, 52428, 13369548, 8943360, 2136473, 11206400, 16763904, 15658496, 16745604, 10027008, 15597568, 16766429, 12733185, 16736768, 16425579, 16767167, 7620096, 16750848, 16771473, 10057472, 16777145, 6394113, 8899328, 11206400, 14548127, 26112, 43520, 62720, 11993014, 25670, 110971, 61093, 7011535, 25219, 50886, 61166, 10289151, 153, 26367, 2797311, 11198463, 3014772, 5243334, 8334079, 14138879, 8913032, 16729855, 16756735, 11338573, 15597672, 15952037, 16757203, 10066329, 16777215, 2631720 };

		public static string DecompileWeevilDef(string definition, bool indented = false)
        {
			try
            {
				int ht = Convert.ToInt32(definition.Substring(0, 1));
				int hc = clrs1[Convert.ToInt32(definition.Substring(1, 2))];
				int bt = Convert.ToInt32(definition.Substring(3, 1));
				int bc = clrs1[Convert.ToInt32(definition.Substring(4, 2))];
				int et = Convert.ToInt32(definition.Substring(6, 1));
				int ec = clrs2[Convert.ToInt32(definition.Substring(7, 2))];
				int lids = Convert.ToInt32(definition.Substring(9, 1));
				int at = Convert.ToInt32(definition.Substring(10, 2));
				int ac = clrs1[Convert.ToInt32(definition.Substring(12, 2))];
				int lc = clrs1[Convert.ToInt32(definition.Substring(14, 2))];
				int lt = Convert.ToInt32(definition.Substring(16, 2));

				return JsonConvert.SerializeObject(new WeevilStructure(ht, hc, bt, bc, et, ec, lids, at, ac, lt, lc), (!!indented ? Formatting.Indented : Formatting.None));
			}
			catch(Exception) { return null; }
        }

		public static string CompileWeevilDef(string json)
        {
			try
            {
				var o = JsonConvert.DeserializeObject<WeevilStructure>(json);
				string def = "";

				def += o.HeadType.ToString();
				def += GetClrIndex(1, o.HeadColor);
				def += o.BodyType.ToString();
				def += GetClrIndex(1, o.BodyColor);
				def += o.EyeType.ToString();
				def += GetClrIndex(2, o.EyeColor);
				def += o.Lids.ToString();

				var loc3 = "";
				if (o.AntennaType < 10)
					loc3 = "0";

				def += loc3 + o.AntennaType.ToString();
				def += GetClrIndex(1, o.AntennaColor);
				def += GetClrIndex(1, o.LegsColor);

				loc3 = "";
				if (o.LegsType < 10)
					loc3 = "0";

				def += loc3 + o.LegsType.ToString();
				return def;
            }
			catch(Exception) { return null; }
        }

		private static string GetClrIndex(int param1, int param2)
        {
			var loc3 = new int[] { };
            switch (param1)
            {
				case 1:
					loc3 = clrs1;
					break;
				case 2:
					loc3 = clrs2;
					break;
				default:
					break;
            }

			var loc4 = -1;
			var loc5 = 0;

			while(loc5 < loc3.Length)
            {
				if(loc3[loc5] == param2)
                {
					loc4 = loc5;
					break;
                }
				loc5++;
            }

			if (loc4 >= 0 && loc4 < 10)
				return "0" + loc4.ToString();
			return loc4.ToString();
        }

		public static string GetDefaultDefinition()
            => "101101406100171700";

	}
}
