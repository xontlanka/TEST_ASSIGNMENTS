using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Security;
using System.Web.SessionState;
using XONT.Common.Data;
using XONT.Ventura.AppConsole;
using XONT.VENTURA.SOMNT24;

namespace XONT.VENTURA.SOMNT24
{
    public class Global : HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            /////to comment on publish
            //Session["Theme"] = "Blue";
            //Session["Main_Language"] = LanguageChange.Language.English;
            //User _user = new User { UserName = "demo2", PowerUser = "1", BusinessUnit = "XONT", UserLevelGroup = "USER" };
            //Session["Main_UserName"] = "demo2";
            //Session["Main_LoginUser"] = _user;
            //Session["Main_BusinessUnit"] = "XONT";

            //BusinessUnit businessunit = new BusinessUnit { BusinessUnitName = "XONT", AddressLine1 = "No55", AddressLine2 = "33", AddressLine3 = "Lane", AddressLine4 = "Lane" };
            //Session["Main_BusinessUnitDetail"] = businessunit;
            /////to comment on publish

            //Session["Theme"] = "Blue";
            //Session["Main_Language"] = LanguageChange.Language.English;
            //User _user = new User { UserName = "xontadmin", PowerUser = "1", BusinessUnit = "SJAP", UserLevelGroup = "USER" };
            //Session["Main_UserName"] = "xontadmin";
            //Session["Main_LoginUser"] = _user;
            //Session["Main_BusinessUnit"] = "SJAP";

            //BusinessUnit businessunit = new BusinessUnit { BusinessUnitName = "SJAP", AddressLine1 = "No55", AddressLine2 = "33", AddressLine3 = "Lane", AddressLine4 = "Lane" };
            //Session["Main_BusinessUnitDetail"] = businessunit;

            //////to comment on publish
            //Session["Theme"] = "Blue";
            //Session["Main_Language"] = LanguageChange.Language.English;
            //User _user = new User { UserName = "xontadmin", PowerUser = "1" };
            //_user.BusinessUnit = "XONT";
            //_user.UserLevelGroup = "USER";
            //Session["Main_LoginUser"] = _user;
            //Session["Main_BusinessUnit"] = "XONT";
            //////to comment on publish
        }


        protected void Application_PostAuthorizeRequest()
        {

            if (IsWebApiRequest())
            {
                HttpContext.Current.SetSessionStateBehavior(SessionStateBehavior.Required);
            }
        }

        private bool IsWebApiRequest()
        {
            return HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath.StartsWith(WebApiConfig.UrlPrefixRelative);
        }

        
    }
}