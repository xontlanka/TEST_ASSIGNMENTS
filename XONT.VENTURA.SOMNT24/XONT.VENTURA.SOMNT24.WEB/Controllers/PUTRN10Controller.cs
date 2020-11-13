using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using XONT.Common.Data;
using XONT.Common.Message;
using XONT.Ventura.AppConsole;
using XONT.Ventura.Common;
using XONT.Ventura.Common.ConvertDateTime;
using XONT.Ventura.Common.Prompt;
using XONT.VENTURA.SOMNT24;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using System.Text;
using XONT.VENTURA.V2UTL01;

namespace XONT.VENTURA.SOMNT24
{
    [RoutePrefix("api/SOMNT24")]
    public class SOMNT24Controller : ApiController
    {
        private ReturnTypeManager returnManager = new ReturnTypeManager();
        private User _user = null;
        private MessageSet _message = null;
        private string update = null;
        //private string update;
        
        //Post api/<controller>
        //List Return Type Data
        [Route("ListReturnTypeData")]
        [HttpPost]
        public Object ListReturnTypeData(Selection selection)
        {
            try
            {
                _user = GetUser();
                selection.BusinessUnit = _user.BusinessUnit.ToString().Trim();
                selection.ModuleCode = selection.ModuleCode.ToString().Trim();
                selection.ModuleCodeDesc = selection.ModuleCodeDesc.ToString().Trim();
                selection.RetnType = selection.RetnType.ToString().Trim();
                selection.Description = selection.Description.ToString().Trim();
                selection.FirstRow = selection.FirstRow;
                selection.LastRow = selection.LastRow;
                int totalRow = 0;

                DataTable SelectedOrders = returnManager.GetGridData(selection, out totalRow, ref _message);

                if (_message != null)
                {
                    return GetErrorMessageRespose(_message);
                }

                return new object[] { SelectedOrders, totalRow };
            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "ListReturnTypeData");
            }
            
        }

        // GET api/<controller>
        //Get Module Prompt Data
        [Route("GetModulePromptData")]
        [HttpGet]
        public Object GetModulePromptData()
        {
            try
            {
                _user = GetUser();

                DataTable dt = returnManager.GetModulePromptData(_user.BusinessUnit.ToString().Trim(), ref _message);

                if (_message != null)
                {
                    var response = Request.CreateResponse(HttpStatusCode.InternalServerError, _message);
                    return response;
                }
                return dt;
            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "GetModulePromptData");
            }
            
        }

        // GET api/<controller>
        //Get Module Prompt Data
        [Route("GetModulePromptDataForNew")]
        [HttpGet]
        public Object GetModulePromptDataForNew()
        {
            try
            {
                _user = GetUser();

                DataTable dt = returnManager.GetModulePromptDataForNew(_user.BusinessUnit.ToString().Trim(), ref _message);

                if (_message != null)
                {
                    var response = Request.CreateResponse(HttpStatusCode.InternalServerError, _message);
                    return response;
                }
                return dt;
            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "GetModulePromptDataForNew");
            }

        }


        // GET api/<controller>
        //Get Category Prompt Data
        [Route("GetCategoryPromptData")]
        [HttpGet]
        public Object GetCategoryPromptData()
        {
            try
            {
                _user = GetUser();

                DataTable dt = returnManager.GetCategoryPromptData(_user.BusinessUnit.ToString().Trim(), ref _message);

                if (_message != null)
                {
                    var response = Request.CreateResponse(HttpStatusCode.InternalServerError, _message);
                    return response;
                }
                return dt;
            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "GetCategoryPromptData");
            }
            
        }


        // GET api/<controller>
        //Get SeletedReturnType
        [Route("SeletedReturnType")]
        [HttpGet]
        public Object SeletedReturnType(string moduleCode, string returnType)
        {
            try
            {
                _user = GetUser();

                ReturnType retnType = new ReturnType();
                retnType = returnManager.SeletedReturnType(_user.BusinessUnit.ToString().Trim(), moduleCode, returnType, ref _message);

                if (_message != null)
                {
                    return GetErrorMessageRespose(_message);
                }

                return retnType;
            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "SeletedReturnType");
            }

        }


        //Post api/<controller>
        //LInsertReturnType
        [Route("InsertReturnType")]
        [HttpPost]
        public Object InsertReturnType([FromBody]Object formData)
        {
            bool success = false;
            try
            {
                dynamic returnData = formData;

                _user = GetUser();

                ReturnType rtnType = new ReturnType();
                rtnType.BusinessUnit = _user.BusinessUnit.ToString().Trim();
                rtnType.ModuleCode = returnData.ModuleCode.ToString().Trim();
                rtnType.RetnType = returnData.ReturnType.ToString().Trim();
                rtnType.Description = returnData.Description.ToString().Trim();
                rtnType.ReturnCategory = returnData.ReturnCategory.ToString().Trim();
                rtnType.TimeStamp = (byte[])returnData.TimeStamp;


                if (returnData.SalableReturn == true)
                {
                    rtnType.ProcessingRequired = "1";
                }
                else
                {
                    rtnType.ProcessingRequired = "0";
                }

                if (returnData.Active == true)
                {
                    rtnType.Status = "1";
                }
                else
                {
                    rtnType.Status = "0";
                }

                if (returnData.DeductFromSales == true)
                {
                    rtnType.ReturnDeductionType = "1";
                }
                else
                {
                    rtnType.ReturnDeductionType = "0";
                }

                if (returnData.ReturnValueValidation == "No")
                {
                    rtnType.ValidateReturnValue = "0";
                }

                else if (returnData.ReturnValueValidation == "Mandatory")
                {
                    rtnType.ValidateReturnValue = "1";
                }
                else
                {
                    rtnType.ValidateReturnValue = "2";
                }

                
                if (returnData.pageType == "new" || returnData.pageType == "newBasedOn")//New Or NewBaseOn
                {
                    ReturnType availableRetType = new ReturnType();
                    availableRetType = returnManager.SeletedReturnType(_user.BusinessUnit.ToString().Trim(), rtnType.ModuleCode, rtnType.RetnType, ref _message);
                    if (availableRetType.RetnType != null)//Check Item is Exist
                    {
                        success = false;
                        MessageSet message = MessageCreate.CreateUserMessage(200011, "Return Type", "", "", "", "", "");
                        if (message != null)
                        {
                            //return GetErrorMessageRespose(_message);//V3001 Comment
                            return GetErrorMessageRespose(message);//V3001 Add
                        }

                    }
                    else
                    {
                        //new
                        returnManager.UpdateReturnType(_user.BusinessUnit.ToString().Trim(), _user.UserName.ToString().Trim(), "1", rtnType, ref _message, ref update);
                        if (_message != null)
                        {
                            return GetErrorMessageRespose(_message);
                        }
                        if (update == "1")
                        {
                            success = true;
                        }
                        else
                        {
                            success = false;
                        }
                    }
                }
                else
                {
                    //update
                    returnManager.UpdateReturnType(_user.BusinessUnit.ToString().Trim(), _user.UserName.ToString().Trim(), "2", rtnType, ref _message, ref update);
                    if (_message != null)
                    {
                        return GetErrorMessageRespose(_message);
                    }

                    if (update == "0")
                    {
                        success = false;
                        MessageSet _message = MessageCreate.CreateUserMessage(200042, "", "", "", "", "", "");
                        if (_message != null)
                        {
                            return GetErrorMessageRespose(_message);
                        }
                    }
                    else
                    {
                        success = true;
                    }
                }
               
                return success;

            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "InsertReturnType");
            }
        }


        //Post <api/Controller>
        //ExistTransaction
        [Route("ExistTransaction")]
        [HttpPost]
        public Object ExistTransaction([FromBody]dynamic objectData)
        {
            string selected = "";
            try
            {
                _user = GetUser();
                dynamic formData = objectData.formData;

                if (formData.pageType == "edit")
                {
                    string ExistReturn = formData.ReturnType;

                    DataTable returntype = returnManager.ExistTransactionBLL(_user.BusinessUnit.ToString().Trim(), ExistReturn, ref _message);

                    if (_message != null)
                    {
                        return GetErrorMessageRespose(_message);
                    }

                    if (returntype.Rows.Count > 0)
                    {
                        if (formData.ReturnValueValidation == "No")
                        {
                            selected = "0";
                        }
                        else if (formData.ReturnValueValidation == "Mandatory")
                        {
                            selected = "1";
                        }
                        else if (formData.ReturnValueValidation == "WithConfirmation")
                        {
                            selected = "2";
                        }

                    }

                }
                return selected;
            }
            catch (Exception ex)
            {
                return GetErrorMessageRespose(ex, "ExistTransaction");
            }

        }

        //Get <api/Controller>
        //Get Display Error Message
        [Route("GetDisplayErrorMessage")]
        [HttpGet]
        public Object GetDisplayErrorMessage()
        {
            _message = MessageCreate.CreateUserMessage(200045, "", "", "", "", "", "");
            return GetErrorMessageRespose(_message);
        }

        #region Error Message Handling
        private HttpResponseMessage GetErrorMessageRespose(MessageSet msg)
        {
            return Request.CreateResponse(HttpStatusCode.InternalServerError, msg);
        }
        private HttpResponseMessage GetErrorMessageRespose(Exception ex, string methodName)
        {
            _message = MessageCreate.CreateErrorMessage(0, ex, methodName, "XONT.VENTURA.SOMNT24.WEB.dll");
            return GetErrorMessageRespose(_message);
        }
        #endregion

        #region Get User
        private User GetUser()
        {
            if (_user == null)
            {
                _user = (User)HttpContext.Current.Session["Main_LoginUser"];
            }
            return _user;
        }
        #endregion
        
    }
}