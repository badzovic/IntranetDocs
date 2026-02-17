<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeBehind="DocGen.aspx.cs" Inherits="IntranetDocs._DocGen" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
   <asp:Label ID="lblLink" runat="server"></asp:Label>
   <br />
   <asp:Label ID="lblError" runat="server" Text="Korisnički podaci između baze podataka i domene nisu sinhronizovani! Kontaktirajte ITT (197)." Visible="false"></asp:Label>
   <br />
   <asp:Label ID="lblErrorInfo" runat="server" Text="" Visible="false"></asp:Label>
</asp:Content>
