using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeevilFlux.MiniJson;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Threading;
using WebSocketSharp;
using System.Xml;

namespace WeevilFlux
{
    public static class AsyncApis
    {

        public static string WeevilName = "";
        public static string WeevilPassword = "";
        public static string WeevilIdx = "";
        public static string WeevilDef = "";
        public static string Tycoon = "";
        public static string LoginKey = "";
        public static string UserCookies = "";
        public static bool LoggedIn = false;

        public static async Task BotLogin(string username, string password)
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    await Task.Run(() => {
                        string jsonData = Json.Serialize(new Dictionary<object, object>() { { "weevilName", username }, { "weevilPassword", password } });
                        c.Headers[HttpRequestHeader.ContentType] = "application/json";
                        Task<byte[]> responseData = c.UploadDataTaskAsync("http://ipfinder.hol.es/bws/weevilflux/login.php", "POST", Encoding.UTF8.GetBytes(jsonData));
                        responseData.Wait();

                        try
                        {
                            Dictionary<string, object> jsonResponse = (Dictionary<string, object>)Json.Deserialize(Encoding.UTF8.GetString(responseData.Result));
                            if (jsonResponse["responseCode"].ToString() != "1")
                                MessageBox.Show(jsonResponse["message"].ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            else if (jsonResponse["responseCode"].ToString() == "1" && jsonResponse["message"].ToString() == "Success")
                            {
                                Dictionary<string, object> weevilData = (Dictionary<string, object>)jsonResponse["weevilData"];
                                WeevilName = username;
                                WeevilPassword = password;
                                WeevilIdx = weevilData["userIdx"].ToString();
                                WeevilDef = weevilData["userDef"].ToString();
                                Tycoon = weevilData["userTycoon"].ToString();
                                LoginKey = weevilData["loginKey"].ToString();
                                UserCookies = weevilData["userCookies"].ToString();
                                LoggedIn = true;
                                MessageBox.Show("Successfully logged into weevil " + username, "WeevilFlux | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception x) { MessageBox.Show("Could not parse response data. " + x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    });
                }
            }
            catch(Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static async Task SendFriendRequest()
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    await Task.Run(() => {
                        string jsonData = Json.Serialize(new Dictionary<object, object>() { { "weevilName", WeevilName }, { "weevilPassword", WeevilPassword }, { "loginKey", LoginKey }, { "userCookies", UserCookies } });
                        c.Headers[HttpRequestHeader.ContentType] = "application/json";
                        Task<byte[]> responseData = c.UploadDataTaskAsync("http://ipfinder.hol.es/bws/weevilflux/add-yourself.php", "POST", Encoding.UTF8.GetBytes(jsonData));
                        responseData.Wait();

                        try
                        {
                            Dictionary<string, object> jsonResponse = (Dictionary<string, object>)Json.Deserialize(Encoding.UTF8.GetString(responseData.Result));
                            if (jsonResponse["responseCode"].ToString() != "1")
                                if(jsonResponse["responseCode"].ToString() != "2")
                                    MessageBox.Show(jsonResponse["message"].ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                else
                                {
                                    LoggedIn = false;
                                    MessageBox.Show("Successfully added yourself to your buddy list, but could not retrieve updated user information. Please relog from the Login tab to continue using the tool!", "WeevilFlux | Semi-Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            else if (jsonResponse["responseCode"].ToString() == "1" && jsonResponse["message"].ToString() == "Success")
                            {
                                Dictionary<string, object> weevilData = (Dictionary<string, object>)jsonResponse["weevilData"];
                                WeevilIdx = weevilData["userIdx"].ToString();
                                Tycoon = weevilData["userTycoon"].ToString();
                                LoginKey = weevilData["loginKey"].ToString();
                                UserCookies = weevilData["userCookies"].ToString();
                                MessageBox.Show("Successfully added yourself to your buddy list!", "WeevilFlux | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception x) { MessageBox.Show("Could not parse response data. " + x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    });
                }
            }
            catch (Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static async Task EarnMulchFromMushrooms()
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    await Task.Run(() => {
                        int amountEarned = 0;
                        c.Headers.Add("Cookie", UserCookies);

                        for(int i = 0; i < 10; i++)
                        {
                            try
                            {
                                c.Headers[HttpRequestHeader.UserAgent] = @"JjsHD1337" + new Random().Next().ToString();
                                string St = new Random().Next(100000, 999999).ToString();
                                Task<byte[]> responseData = c.UploadValuesTaskAsync("https://lb.binweevils.com/rewards/collect-dosh?rndVar=" + new Random().NextDouble().ToString(), "POST", new NameValueCollection() { { "total", "1100" }, { "hash", CreateMD5("P07aJK8soogA815CxjkTcA==" + WeevilIdx + "1100" + St) }, { "st", St }, { "idx", WeevilIdx } });
                                responseData.Wait();

                                if (Encoding.UTF8.GetString(responseData.Result).Contains("err=1&x=y"))
                                    amountEarned = amountEarned + 1100;
                            }
                            catch(Exception) { continue; }
                        }

                        MessageBox.Show("Successfully generated " + amountEarned.ToString() + " mulch to your account.", "WeevilFlux | Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    });
                }
            }
            catch(Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static async Task EarnXpFromMushrooms()
        {
            try
            {
                using (WebClient c = new WebClient())
                {
                    await Task.Run(() => {
                        int amountEarned = 0;
                        string newXp = "";
                        c.Headers.Add("Cookie", UserCookies);

                        for (int i = 0; i < 30; i++)
                        {
                            try
                            {
                                c.Headers[HttpRequestHeader.UserAgent] = @"JjsHD1337" + new Random().Next().ToString();
                                string St = new Random().Next(100000, 999999).ToString();
                                Task<byte[]> responseData = c.UploadValuesTaskAsync("https://lb.binweevils.com/rewards/collect-xp?rndVar=" + new Random().NextDouble().ToString(), "POST", new NameValueCollection() { { "total", "80" }, { "hash", CreateMD5("P07aJK8soogA815CxjkTcA==" + WeevilIdx + "80" + St) }, { "st", St }, { "idx", WeevilIdx } });
                                responseData.Wait();

                                string responseString = Encoding.UTF8.GetString(responseData.Result);

                                if(responseString.Contains("err=1&x=y"))
                                {
                                    if (newXp != responseString.Split(new string[] { "xp=" }, StringSplitOptions.None)[1].Split(new string[] { "&" }, StringSplitOptions.None)[0])
                                    {
                                        newXp = responseString.Split(new string[] { "xp=" }, StringSplitOptions.None)[1].Split(new string[] { "&" }, StringSplitOptions.None)[0];
                                        amountEarned = amountEarned + 80;
                                    }
                                    else
                                        break;
                                }
                            }
                            catch (Exception) { continue; }
                        }

                        MessageBox.Show("Successfully generated " + amountEarned.ToString() + " xp to your account.", "WeevilFlux | Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    });
                }
            }
            catch (Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static async Task<bool> HaxorizeWeevilDef(string def)
        {
            try
            {
                return await Task.Run(() =>
                {
                    using (WebSocket ws = new WebSocket("wss://bw-socket-02.binweevils.com:80"))
                    {
                        bool sentReq = false;
                        bool success = false;

                        foreach (var ran in UserCookies.Split(';'))
                            if(!string.IsNullOrEmpty(ran) && !string.IsNullOrWhiteSpace(ran))
                                ws.SetCookie(new WebSocketSharp.Net.Cookie(ran.Replace(" ", "").Split('=')[0], ran.Replace(" ", "").Split('=')[1]));

                        ws.OnMessage += (sender, e) =>
                        {
                            Dictionary<string, object> jsonResponse = (Dictionary<string, object>)Json.Deserialize(e.Data);

                            switch(jsonResponse["cn"].ToString())
                            {
                                case "login.notify-websocket-connection":
                                    if (jsonResponse["httpCode"].ToString() != "200" && jsonResponse["responseCode"].ToString() != "1")
                                        ws.Close();
                                    return;
                                case "weevil.change-def":
                                    if (jsonResponse["httpCode"].ToString() == "200" && jsonResponse["responseCode"].ToString() == "1")
                                        success = true;
                                    ws.Close();
                                    return;
                                default:
                                    return;
                            }
                        };

                        ws.OnError += (sender, e) =>
                        {
                            MessageBox.Show(e.Message, "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ws.Close();
                        };

                        ws.Connect();
                        
                        while(ws.IsAlive)
                        {
                            if(!sentReq)
                            {
                                ws.Send("weevil/change-def{\"def\":\"" + def + "\"}");
                                sentReq = true;
                            }
                        }

                        return success;
                    }
                });
            }
            catch(Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }

        public static async Task<List<string>> GetPlantStats()
        {
            try
            {
                return await Task.Run(() =>
                {
                    using(WebClient c = new WebClient())
                    {
                        c.Headers[HttpRequestHeader.UserAgent] = @"JjsHD1337" + new Random().Next().ToString();
                        c.Headers.Add("Cookie", UserCookies);

                        Task<byte[]> responseData = c.UploadValuesTaskAsync("https://lb.binweevils.com/garden/get-plant-configs?rndVar=" + new Random().NextDouble().ToString(), "POST", new NameValueCollection() { { "userID", WeevilName } });
                        responseData.Wait();

                        try
                        {
                            List<string> plantResults = new List<string>();
                            XmlDocument xmlDocument = new XmlDocument();
                            xmlDocument.LoadXml(Encoding.UTF8.GetString(responseData.Result));

                            XmlNode xmlNode = xmlDocument.SelectSingleNode("/plantConfigs");
                            XmlNodeList xmlNodeList = xmlNode.SelectNodes("plant");

                            foreach(XmlNode plant in xmlNodeList)
                            {
                                if (plant.Attributes.GetNamedItem("cat").Value != "1")
                                    plantResults.Add(plant.Attributes.GetNamedItem("name").Value + ":" + plant.Attributes.GetNamedItem("id").Value + " | " + Garden.PlantStateNonPerishable(Convert.ToInt32(plant.Attributes.GetNamedItem("age").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("growTime").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("cycleTime").Value)));
                                else
                                    plantResults.Add(plant.Attributes.GetNamedItem("name").Value + ":" + plant.Attributes.GetNamedItem("id").Value + " | " + Garden.PlantStatePerishable(Convert.ToInt32(plant.Attributes.GetNamedItem("age").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("growTime").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("cycleTime").Value)));
                            }

                            return plantResults;
                        }
                        catch(Exception) { MessageBox.Show("Could not parse response data.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return new List<string>(); }
                    }
                });
            }
            catch (Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return new List<string>(); }
        }

        public static async Task<bool> HarvestPlant(string plantid)
        {
            try
            {
                return await Task.Run(() =>
                {
                    using(WebClient c = new WebClient())
                    {
                        c.Headers[HttpRequestHeader.UserAgent] = @"JjsHD1337" + new Random().Next().ToString();
                        c.Headers.Add("Cookie", UserCookies);

                        Task<byte[]> responseData = c.UploadValuesTaskAsync("https://lb.binweevils.com/garden/harvest-plant?rndVar=" + new Random().NextDouble().ToString(), "POST", new NameValueCollection() { { "plantID", plantid.Replace(" ", "") } });
                        responseData.Wait();

                        if (Encoding.UTF8.GetString(responseData.Result).Contains(plantid.Replace(" ", "")))
                            return true;
                        else
                            return false;
                    }
                });
            }
            catch (Exception x) { MessageBox.Show(x.ToString(), "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }

        private static string CreateMD5(string input)
        {
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

    }
}
