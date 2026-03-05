using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Trans_Id_Generation
	{
		Task<Model.Iotp_Trans_Id_Generation> Dispute(
		string? iotptrans_Id = null
		);
		Task<Model.Iotp_Trans_Id_Generation> Dispute_Cancel(
		string? iotptrans_Id = null
		);
		Task<Model.Iotp_Trans_Id_Generation> Payment(
		string? iotptrans_Id = null,
		string? profile_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Iotp_Trans_Id_Generation> Profile(
		string? iotptrans_Id = null,
		string? profile_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Iotp_Trans_Id_Generation> Refund(
		string? iotptrans_Id = null
		);
		Task<Model.Iotp_Trans_Id_Generation> Refund_Cancel(
		string? iotptrans_Id = null
		);
		Task<Model.Iotp_Trans_Id_Generation> Void(
		string? iotptrans_Id = null
		);
	}
}
