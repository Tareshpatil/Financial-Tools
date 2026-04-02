<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormView.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="ZWFC1030.aspx.cs" Inherits="Page_ZWFC1030" Title="Untitled Page" %>
<%@ MasterType VirtualPath="~/MasterPages/FormView.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" runat="Server">
    <px:pxdatasource id="ds" runat="server" visible="True" width="100%"
        typename="ZWFinancialPeriodCloseTool.ZWFTPeriodConfigurationMaint"
        primaryview="PeriodConfiguration">
        <callbackcommands>
<px:PXDSCallbackCommand Name="AutomaticaTaskGeneration" Visible="False" DependOnGrid="grid" CommitChanges="True" />
<px:PXDSCallbackCommand Name="MarkReminderSent" Visible="False" DependOnGrid="grid" CommitChanges="True" />
 
 
        </callbackcommands>
    </px:pxdatasource>
</asp:Content>
<asp:Content ID="cont2" ContentPlaceHolderID="phF" runat="Server">
    <px:pxformview id="form" runat="server" datasourceid="ds" datamember="PeriodConfiguration" width="100%" allowautohide="false">
        <template>
            <px:pxlayoutrule LabelsWidth="M" ColumnWidth="" controlsize="" runat="server" id="CstPXLayoutRule1" startcolumn="True"></px:pxlayoutrule>
            <px:pxselector runat="server" id="CstPXSelector1" datafield="PeriodID" commitchanges="True" AutoRefresh="true"></px:pxselector>
            <px:pxselector width="300px" runat="server" id="CstPXSelector17" datafield="BranchID" commitchanges="True"></px:pxselector>
            <px:pxselector runat="server" id="CstPXSelector11" datafield="Planid" commitchanges="True"></px:pxselector>
            <px:pxlayoutrule runat="server" id="CstPXLayoutRule2" startcolumn="True"></px:pxlayoutrule>
	<px:PXTextEdit Width="250px" runat="server" ID="CstPXTextEdit3" DataField="ActionTaskID" ></px:PXTextEdit>
	<px:PXTextEdit Width="250px" Enabled="False" runat="server" ID="CstPXTextEdit11" DataField="FromYear" ></px:PXTextEdit>
            <px:pxselector Width="250px" runat="server" id="CstPXSelector7" datafield="ToYear" commitchanges="True"></px:pxselector>
            <px:pxtextedit Width="250px" runat="server" id="CstPXTextEdit14" datafield="PlanName" enabled="False"></px:pxtextedit></template>
    </px:pxformview>
    <px:pxgrid autoadjustcolumns="True" height="400px" runat="server" id="CstPXGrid5">
        <levels>
            <px:pxgridlevel datamember="PeriodDetails">
                <columns>
                    <px:pxgridcolumn type="CheckBox" datafield="Selected" width="50"></px:pxgridcolumn>
                    <px:pxgridcolumn datafield="FinPeriodFormatted" width="90"></px:pxgridcolumn>
                    <px:pxgridcolumn datafield="StartDate" width="90"></px:pxgridcolumn>
                    <px:pxgridcolumn datafield="EndDate" width="90"></px:pxgridcolumn>
                    <px:pxgridcolumn datafield="Description" width="90"></px:pxgridcolumn>
                </columns>
            </px:pxgridlevel>
        </levels>
    </px:pxgrid>
</asp:Content>