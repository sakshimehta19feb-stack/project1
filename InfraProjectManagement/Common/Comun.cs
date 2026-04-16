
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Web.Routing;

namespace InfraProjectManagement.Common
{
    public class Comun
    {
        public const int _pageSize = 10;
        public const int _currentPage = 1;
       
        public static Guid generateUniqueGuid()
        {
            return Guid.NewGuid();
        }
 
        public static bool IsValidPhone(string Phone)
        {
            try
            {
                if (string.IsNullOrEmpty(Phone))
                    return false;
                var r = new Regex(@"^\(?([0-9]{3})\)?[-.●]?([0-9]{3})[-.●]?([0-9]{4})$");
                return r.IsMatch(Phone);
            }
            catch
            {
                return false;
            }
        }

        public static List<SelectListItem> GetStatusData(string value)
        {
            var items = new List<SelectListItem>();
            var data = new SelectListItem();
            data.Text = "Active";
            data.Value = "1";
            items.Add(data);
            data = new SelectListItem();
            data.Text = "InActive";
            data.Value = "0";
            items.Add(data);
            if (!string.IsNullOrEmpty(value))
            {
                items.Where(x => x.Value == value).FirstOrDefault().Selected = true;
            }
            return items;       }

     
        /// <summary>
        /// This method is used to bind the status data
        /// </summary>
        /// <returns></returns>
        public static List<SelectListItem> GetStatusListBoolean(string value)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            SelectListItem data = new SelectListItem();
            data.Text = "Active";
            data.Value = "True";
            items.Add(data);
            data = new SelectListItem();
            data.Text = "InActive";
            data.Value = "False";
            items.Add(data);
            if (!string.IsNullOrEmpty(value))
            {
                items.Where(x => x.Value == value).FirstOrDefault().Selected = true;
            }
            return items;
        }

        /// <summary>
        /// Delete Image at path
        /// </summary>
        /// <param name="path"></param>
        public static void DeleteImage(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path))
                {
                    path = path.Replace("~\\", "");
                    if (File.Exists(path.Trim()))
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        File.Delete(path.Trim());
                    }
                }
            }
            catch (Exception ex)
            {
               
             
            }
        }

        /// <summary>
        /// Delete folder along with its all content
        /// </summary>
        /// <param name="path">string</param>
        public static void DeleteFolder(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path))
                {
                    Directory.Delete(path,true);
                }
            }
            catch (Exception ex)
            {
                
              
            }
        }

        public static string ExtractImageFromVideo(string videoPath, string thumbnailPath, string fileName)
        {
            string thumb = thumbnailPath + fileName + ".jpg";
            try
            {
                System.Diagnostics.Process proc = new Process();
                proc.StartInfo.FileName = HttpContext.Current.Server.MapPath(Convert.ToString(ConfigurationManager.AppSettings["FFMPEGExePath"]));
                proc.StartInfo.Arguments = " -i \"" + videoPath + "\" -f image2 -ss 0:0:1 -vframes 1 -s 150x150 -an \"" + thumb + "\"";
                //The command which will be executed
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.CreateNoWindow = true;
                proc.StartInfo.RedirectStandardOutput = false;
                proc.Start();
                return thumb;
            }
            catch (Exception ex)
            {
                thumb = "";
                return ex.Message;
            }
        }
        public static void CreateFolder()
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/Images")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/Images"));
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/Thumbnails")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/Thumbnails"));
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/Thumbnails_Small")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/Thumbnails_Small"));
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/Cropped")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/Cropped"));
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/Video")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/Video"));
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/Documents")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/Documents"));
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/WebData/temp")))
            {
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/WebData/temp"));
            }
        }

        /// <summary>
        /// This method is used to create the thumbnails of the image according to specified width
        /// </summary>
        /// <param name="imagePath">This parameter is used to get the path of the image</param>
        /// <param name="imageWidth">This parameter is used to get the widthof the thumbnails  </param>
        /// <returns>this method returns the generated thumbnail image.</returns>
        public static System.Drawing.Image CreateImageThumbnail(string imagePath, int imageWidth)
        {
            var myImage = System.Drawing.Image.FromFile(imagePath);
            if (myImage.Width > imageWidth)
            {
                double ratio = Convert.ToDouble(imageWidth) / Convert.ToDouble(myImage.Width);
                double newheight4 = ratio * Convert.ToDouble(myImage.Height);
                int newheight = Convert.ToInt32(newheight4);

                myImage = myImage.GetThumbnailImage(imageWidth, newheight, null, new System.IntPtr());
            }
            return myImage;
        }

        /// <summary>
        /// Gets the string values.
        /// </summary>
        /// <param name="description">The description.</param>
        /// <param name="navigator">The navigator.</param>
        /// <param name="xpath">The xpath.</param>
        /// <returns>string</returns>
        public static string GetStringValues(XPathNavigator navigator, string xpath)
        {
            StringBuilder sb = new StringBuilder();
            XPathNodeIterator bookNodesIterator = navigator.Select(xpath);
            while (bookNodesIterator.MoveNext())
                sb.Append(string.Format("{0}", bookNodesIterator.Current.Value));
            return sb.ToString();
        }

        public static DataTable LINQResultToDataTable<T>(IEnumerable<T> Linqlist)
        {
            DataTable dt = new DataTable();
            PropertyInfo[] columns = null;
            if (Linqlist == null) return dt;
            foreach (T Record in Linqlist)
            {
                if (columns == null)
                {
                    columns = ((Type)Record.GetType()).GetProperties();
                    foreach (PropertyInfo GetProperty in columns)
                    {
                        Type colType = GetProperty.PropertyType;
                        if (colType.Name == "ICollection`1")
                        { }
                        else
                        {
                            if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition()
                            == typeof(Nullable<>)))
                            {
                                colType = colType.GetGenericArguments()[0];
                            }

                            dt.Columns.Add(new DataColumn(GetProperty.Name, colType));
                        }
                    }
                }

                DataRow dr = dt.NewRow();

                foreach (PropertyInfo pinfo in columns)
                {
                    Type colType = pinfo.PropertyType;
                    if (colType.Name == "ICollection`1")
                    {
                    }
                    else
                    {
                        dr[pinfo.Name] = pinfo.GetValue(Record, null) == null ? DBNull.Value : pinfo.GetValue
                    (Record, null);
                    }
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }

        public static string GetDateOrdinal(string strdate)
        {
            string suffix = "th";
            var date = Convert.ToDateTime(strdate);
            var day = date.Day.ToString();
            if (int.Parse(day) < 11 || int.Parse(day) > 20)
            {
                day = day.ToCharArray()[day.ToCharArray().Length - 1].ToString();
                switch (day)
                {
                    case "1":
                        suffix = "st";
                        break;
                    case "2":
                        suffix = "nd";
                        break;
                    case "3":
                        suffix = "rd";
                        break;
                }
            }
            strdate = string.Format(date.ToString("d{0} MMM, yy"), suffix);
            return strdate;
        }

        public static char GetRandomCharacter()
        {
            Random _random = new Random();
            // This method returns a random lowercase letter.
            // ... Between 'a' and 'z' inclusize.
            int num = _random.Next(0, 26); // Zero to 25
            char let = (char)('a' + num);
            return let;
        }
 
        /// <summary>
        /// Method to save Image in webdata folder
        /// </summary>
        /// <param name="file">HttpPostedFileBase</param>
        /// <param name="ImageWidthSizeTxt">Int32</param>
        /// <param name="createThumbnail">bool. default - true</param>
        /// <param name="folderName">string</param>
        /// <returns>string- Image Path</returns>

        public static string UploadImage(HttpPostedFileBase file, Int32 ImageWidthSizeTxt, bool createThumbnail = true, string folderName = "images")
        {
            var fileName = Path.GetFileName(file.FileName);
            #region Upload Image
            Common.Comun.CreateFolder();
            //.. Get extension of the document
            var fileExtension = fileName.Substring(fileName.LastIndexOf("."), fileName.Length - fileName.LastIndexOf("."));
            //.. Set fullname of the document path

            var MyGuid = Guid.NewGuid();
            fileName = MyGuid.ToString() + fileExtension;
            //.. Create path of the document to save  into the defined physical path.
            var strPath = HttpContext.Current.Request.PhysicalApplicationPath + "WebData\\" + folderName + "\\" + fileName;
            file.SaveAs(strPath);

            if (createThumbnail)
            {
                var myImage = CreateImageThumbnail(strPath, ImageWidthSizeTxt);
                myImage.Save(HttpContext.Current.Request.PhysicalApplicationPath + "WebData\\thumbnails\\" + fileName,
                               fileExtension.ToLower() == ".png" ?
                               System.Drawing.Imaging.ImageFormat.Png :
                               fileExtension.ToLower() == ".gif" ?
                               System.Drawing.Imaging.ImageFormat.Gif :
                               System.Drawing.Imaging.ImageFormat.Jpeg
                               );
                myImage.Dispose();


                var mysmallImage = CreateImageThumbnail(strPath, 100);
                mysmallImage.Save(HttpContext.Current.Request.PhysicalApplicationPath + "WebData\\thumbnails_Small\\" + fileName,
                               fileExtension.ToLower() == ".png" ?
                               System.Drawing.Imaging.ImageFormat.Png :
                               fileExtension.ToLower() == ".gif" ?
                               System.Drawing.Imaging.ImageFormat.Gif :
                               System.Drawing.Imaging.ImageFormat.Jpeg
                               );
                mysmallImage.Dispose();
            }
            return "~/WebData/" + folderName + "/" + fileName;
            #endregion
        }

        /// <summary>
        /// Method to save video in webdata folder
        /// </summary>
        /// <param name="videofile">HttpPostedFileBase</param>
        /// <param name="MyGuid">Guid</param>
        /// <param name="folderName">string</param>
        /// <returns>string- Video Path</returns>
        public static string UploadVideo(HttpPostedFileBase videofile, Guid MyGuid, string folderName = "video")
        {
            var path = "";
            if (videofile != null && videofile.ContentLength > 0)
            {
                var fileName = Path.GetFileName(videofile.FileName);
                Common.Comun.CreateFolder();
                //.. Get extension of the document
                var fileExtension = fileName.Substring(fileName.LastIndexOf("."), fileName.Length - fileName.LastIndexOf("."));
                //.. Set fullname of the document path

                fileName = MyGuid.ToString() + fileExtension;
                //.. Create path of the document to save  into the defined physical path.
                var strPath = HttpContext.Current.Request.PhysicalApplicationPath + "WebData\\"+ folderName + "\\" + fileName;
                videofile.SaveAs(strPath);

                path = "~/WebData/"+ folderName + "/" + fileName;
            }
            return path;

        }
    }
}