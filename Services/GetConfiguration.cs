using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Services
{
    public class GetConfiguration
    {
        GetData data = new GetData();
        public string GetVehileType()
        {
            return data.GetConfiguration("vehicle_type");
        }
        public string GetOpeningHour()
        {
            return data.GetConfiguration("opening_hour");
        }
        public string GetClosingHour()
        {
            return data.GetConfiguration("closing_hour");
        }
        public string GetLimitWeight()
        {
            return data.GetConfiguration("limit_weight");
        }

        public string GetHeight()
        {
            return data.GetConfiguration("height");
        }

        public string GetDepth()
        {
            return data.GetConfiguration("depth");
        }

        public string GetWidth()
        {
            return data.GetConfiguration("width");
        }


        public string GethostSFTP()
        {
            return data.GetConfiguration("host_sftp");
        }

        public string GetPasswordSFTP()
        {
            return data.GetConfiguration("password_sftp");
        }
        public string GetUserSFTP()
        {
            return data.GetConfiguration("user_sftp");
        }
        public string GetLocalpath()
        {
            return data.GetConfiguration("localpath_sftp");
        }

        public string GetToken()
        {
            return data.GetConfiguration("rappi_token");
        }

        internal string GetPreparationTime()
        {
            return data.GetConfiguration("preparation_time");
        }

        public string GetSafetyStock()
        {
            return data.GetConfiguration("safety_stock");
        }

        public string GetClientName_EOM()
        {
            return data.GetConfiguration("client_name_soap_eom");
        }
        public string GetGUID_EOM()
        {
            return data.GetConfiguration("GUID_soap_eom");
        }

    }
}