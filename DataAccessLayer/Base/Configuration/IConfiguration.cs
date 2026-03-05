using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IConfiguration
	{
		Task<Model.Configuration> By_Id(
		int? id = null
		);
		Task<Model.Configuration> Default_Role();
		Task<Model.Configuration> Default_Service_Fee();
		Task<Model.Configuration> Email();
		Task<Model.Configuration> ePay_Redirect();
		Task<Model.Configuration> ePay_Service_URL();
		Task<Model.Configuration> Inactivity_Timeout();
		Task<Model.Configuration> Report_Render();
		Task<Model.Configuration> Report_Viewer();
		Task<Model.Configuration> Save(
		Model.Configuration __data,
		int? id = null
		);
		Task<Model.Configuration> Service_Account();
		Task<Model.Configuration> Two_Factor_Authentication();
	}
}
