<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormDetail.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="ZWFC1020.aspx.cs" Inherits="Page_ZWFC1020" Title="Untitled Page" %>
<%@ MasterType VirtualPath="~/MasterPages/FormDetail.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%"
        TypeName="ZWFinancialPeriodCloseTool.ZWFTTaskConfigurationMaint"
        PrimaryView="Filter">
        <CallbackCommands>
        </CallbackCommands>
    </px:PXDataSource>
</asp:Content>
<asp:Content ID="cont2" ContentPlaceHolderID="phF" runat="Server">
    <px:PXFormView ID="form" runat="server" DataSourceID="ds" DataMember="Filter" Width="100%" Height="" AllowAutoHide="false">
        <Template>
	<px:PXLayoutRule LabelsWidth="200px" ColumnWidth="" runat="server" ID="CstPXLayoutRule4" StartRow="True" ></px:PXLayoutRule>
            <px:PXSelector runat="server" ID="CstPXSelector9" DataField="PlanID" CommitChanges="True"></px:PXSelector>
            <px:PXDateTimeEdit runat="server" ID="CstPXDateTimeEditPeriodEndDate" DataField="PeriodEndDate" Enabled="False"></px:PXDateTimeEdit>
	<px:PXDropDown LabelWidth="" CommitChanges="True" runat="server" ID="CstPXDropDown1" DataField="TaskGenerationMode" ></px:PXDropDown>
            <px:PXLayoutRule runat="server" ID="CstPXLayoutRule12" StartColumn="True" ></px:PXLayoutRule>
            <px:PXTextEdit Width="250px" runat="server" ID="CstPXTextEdit11" DataField="PlanName" Enabled="False"></px:PXTextEdit>
	<px:PXLayoutRule
    runat="server"
    ID="CstPXLayoutRule_TaskNote"
    StartRow="True"
    ColumnSpan="3" ></px:PXLayoutRule>

<px:PXTextEdit CommitChanges="True"
    LabelWidth="60px"
    runat="server"
    ID="CstPXTextEdit_TaskGenerationNote"
    DataField="TaskGenerationNote"
    TextMode="MultiLine"
    Width="100%"
    Height="60px"
    Enabled="False"
    Style="white-space: pre-line; font-weight: 600; color: #555; background-color: #f9f9f9; padding: 6px; border-left: 4px solid #3f8cff;" ></px:PXTextEdit></Template>
    </px:PXFormView>
</asp:Content>
<asp:Content ID="cont3" ContentPlaceHolderID="phG" runat="Server">
    <px:PXGrid ID="grid" runat="server" DataSourceID="ds" Width="100%" Height="150px" SkinID="Details" SyncPosition="True">
        <Levels>
            <px:PXGridLevel DataMember="Tasks">

                <Columns>
                    <px:PXGridColumn DataField="Taskid" Width="80px"></px:PXGridColumn>
                    <px:PXGridColumn DataField="Summary" Width="120px"></px:PXGridColumn>
                    <px:PXGridColumn DataField="EmployeeID" Width="70px"></px:PXGridColumn>
                    <px:PXGridColumn DataField="WorkgroupID" Width="70px" LinkCommand="ViewWorkgroup"></px:PXGridColumn>
                    <px:PXGridColumn DataField="Subledger" Width="70px"></px:PXGridColumn>
                    <px:PXGridColumn DataField="ExpectedDuration" Width="70px"></px:PXGridColumn>
                    <px:PXGridColumn DataField="DaysFromClose" Width="70px"></px:PXGridColumn>
                </Columns>
                <RowTemplate>
                    <px:PXTextEdit ID="EXSummary" runat="server" DataField="Summary" CommitChanges="true" TextMode="MultiLine"></px:PXTextEdit>
                </RowTemplate>
            </px:PXGridLevel>
        </Levels>
        <AutoSize Container="Window" Enabled="True" MinHeight="150"></AutoSize>

    </px:PXGrid>
</asp:Content>