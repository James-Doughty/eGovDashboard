using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserNavigationBar
    {
        private string? _Report_Json;
        private string? _Preferences_Json;

        [Newtonsoft.Json.JsonProperty("id")]
        public int Id { get; set; }
        [Newtonsoft.Json.JsonProperty("friendly_Name")]
        public string? Friendly_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("url")]
        public string? URL { get; set; }
        [Newtonsoft.Json.JsonProperty("order")]
        public int Order { get; set; }
        [Newtonsoft.Json.JsonProperty("parent_Id")]
        public int? Parent_Id { get; set; }

        [Newtonsoft.Json.JsonProperty("Report_Json")]
        public string? Report_Json
        {
            set
            {
                this._Report_Json = value;
            }
        }
        [Newtonsoft.Json.JsonProperty("Reports")]
        public IList<Report_Page_Access_Control>? Reports
        {
            get
            {
                if (Extension.hasValue(_Report_Json) && _Report_Json != null && _Reports == null)
                {
                    _Reports = Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Report_Page_Access_Control>>(_Report_Json);
                    Report_Json = null;
                }
                return _Reports;
            }
        }

        private IList<Report_Page_Access_Control>? _Reports = null;



        [Newtonsoft.Json.JsonProperty("PreferencesJson")]
        public string? Preferences_Json
        {
            set
            {
                this._Preferences_Json = value;
            }
        }
        [Newtonsoft.Json.JsonProperty("preferences")]
        public IList<Preference>? Preferences
        {
            get
            {
                if (Extension.hasValue(_Preferences_Json) && _Preferences_Json != null && _PreferencesJson == null)
                {
                    _PreferencesJson = Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Preference>>(_Preferences_Json);
                    Report_Json = null;
                }
                return _PreferencesJson;
            }
            set
            {
                _PreferencesJson = value;
            }
        }

        private IList<Preference>? _PreferencesJson = null;
    }
}
