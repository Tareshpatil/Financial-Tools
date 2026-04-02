<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormView.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="ZWFC5010.aspx.cs" Inherits="Page_ZWFC5010" Title="Untitled Page" %>

<%@ MasterType VirtualPath="~/MasterPages/FormView.master" %>
<asp:Content ID="cont1" ContentPlaceHolderID="phDS" runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%" TypeName="ZWFinancialPeriodCloseTool.ZWFTManualTaskGenerationProcess" PrimaryView="Plans">
        <CallbackCommands>
            <px:PXDSCallbackCommand Name="ViewConnectedTasks" Visible="False" DependOnGrid="grid" CommitChanges="True" />
        </CallbackCommands>
    </px:PXDataSource>
</asp:Content>
<asp:Content ID="cont2" ContentPlaceHolderID="phF" runat="Server">
    <px:PXFormView runat="server" ID="CstFormView4" DataMember="Filter" Width="100%">
        <Template>
            <px:PXTextEdit runat="server" ID="CstPXTextEdit1" DataField="FromYear"></px:PXTextEdit>
	<px:PXLayoutRule ColumnWidth="50%" runat="server" ID="CstPXLayoutRule3" StartColumn="True" ></px:PXLayoutRule>
            <px:PXSelector runat="server" ID="CstPXSelector2" DataField="ToYear" CommitChanges="true"></px:PXSelector>
	<px:PXLayoutRule runat="server" ID="CstPXLayoutRule5" StartRow="True" /></Template>
    
	<AutoSize MinWidth="100" ></AutoSize></px:PXFormView>
    <px:PXGrid AutoAdjustColumns="True" ID="grid" runat="server" DataSourceID="ds" Width="100%" Height="150px" SkinID="Primary" AllowAutoHide="false">
        <Levels>
            <px:PXGridLevel DataMember="Plans">
                <Columns>
	<px:PXGridColumn DataField="Selected" Width="60" Type="CheckBox"></px:PXGridColumn>
	<px:PXGridColumn DataField="PlanPeriod" Width="140" ></px:PXGridColumn>
                    <px:PXGridColumn DataField="PlanID" Width="140"></px:PXGridColumn>
                    <px:PXGridColumn DataField="PlanName" Width="220"></px:PXGridColumn>
                    <px:PXGridColumn DataField="GenerationMode" Width="140"></px:PXGridColumn>
                    <px:PXGridColumn DataField="BranchID" Width="140"></px:PXGridColumn>
	<px:PXGridColumn DataField="ConnectedTasks" Width="120" LinkCommand="ViewConnectedTasks" ></px:PXGridColumn></Columns>
            </px:PXGridLevel>
        </Levels>
        <AutoSize Container="Window" Enabled="True" MinHeight="150"></AutoSize>
        <ActionBar></ActionBar>
    </px:PXGrid>
</asp:Content>