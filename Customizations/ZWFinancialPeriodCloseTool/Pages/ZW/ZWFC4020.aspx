<%@ Page Language="C#" MasterPageFile="~/MasterPages/ListView.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="ZWFC4020.aspx.cs" Inherits="Page_ZWFC4020" Title="Untitled Page" %>
<%@ MasterType VirtualPath="~/MasterPages/ListView.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" Runat="Server">
	<px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%"
        TypeName="ZWFinancialPeriodCloseTool.ZWFTPlanManagementMaint"
        PrimaryView="Plans"
        >
		<CallbackCommands>
			<px:PXDSCallbackCommand Name="ViewPlan" Visible="False" DependOnGrid="grid" />
			<px:PXDSCallbackCommand Name="ViewConnectedTasks" Visible="False" DependOnGrid="grid" CommitChanges="True" />
		</CallbackCommands>
	</px:PXDataSource>
</asp:Content>
<asp:Content ID="cont2" ContentPlaceHolderID="phL" runat="Server">
	<px:PXGrid AllowPaging="True" PageSize="20" ID="grid" runat="server" DataSourceID="ds" Width="100%" Height="150px" SkinID="Primary" AllowAutoHide="false">
		<Levels>
			<px:PXGridLevel DataMember="Plans">
			    <Columns>
                                  <px:PXGridColumn Width="100px" DataField="PlanID" LinkCommand="ViewPlan"></px:PXGridColumn>
					<px:PXGridColumn Width="100px"  DataField="PlanName"></px:PXGridColumn>
					<px:PXGridColumn Width="100px" DataField="Status" ></px:PXGridColumn>
                                     <px:PXGridColumn Width="100px"  DataField="ConnectedPeriods"></px:PXGridColumn>
                                    <px:PXGridColumn Width="100px"  DataField="ConnectedTasks" LinkCommand="ViewConnectedTasks"></px:PXGridColumn></Columns></px:PXGridLevel>			
		</Levels>
		<AutoSize Container="Window" Enabled="True" MinHeight="150" ></AutoSize>
		<ActionBar >
		</ActionBar>
	</px:PXGrid>
</asp:Content>