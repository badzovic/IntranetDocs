using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Aspose.Words;
using System.IO;
using System.Security.AccessControl;
using System.Web.Script.Serialization;
using System.Security.Principal;

namespace IntranetDocs {
    public partial class _DocGen : System.Web.UI.Page {

        public static T FromJson<T>(string input) {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Deserialize<T>(input);
        }

        public static string ToJson(object input) {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(input);
        }

        protected void Page_Load(object sender, EventArgs e) {
            try {
                MySQL mysql = new MySQL();
                //GET
                string type = Request.QueryString["vrsta"] ?? " ";


                //POST
                string date = Request.Form["datumba"] ?? " ";
                string publisher = Request.Form["izdavac"] ?? " ";
                string subject = Request.Form["predmet"] ?? " ";
                string body = Request.Form["body"] ?? " "; //13.03.2013.
                string prima = Request.Form["prima"] ?? " "; //18.03.2013.
                string name = Request.Form["ime"] ?? " ";
                string language = Request.Form["lang"] ?? " ";
                string function = Request.Form["funkcija"] ?? " ";
                string JMBG = Request.Form["autor"] ?? " ";
                string loginIme = Request.Form["intranet_ime"] ?? "";
                string loginPrezime = Request.Form["intranet_prezime"] ?? "";
                string authorFunction = Request.Form["autor_funkcija"] ?? "";
                string domainLogon = Request.Form["domain_logon"] ?? "";                
                string loginName = loginPrezime + " " + loginIme;

                string potpis = name + "|" + function;
                string veza_protokol = Request.Form["veza_txt"] ?? " ";
                string veza_protokol2 = Request.Form["veza_txt2"] ?? " ";
                string povjerljivost = Request.Form["povjerljivost"] ?? " ";
                string primaociJSON = "";

                switch (type) {
                    case "ID":
                    case "DOP":

                        if (prima.Trim() != "") //ako je podesen PRIMALAC, npr za ID u slucaju promjene radnog mjesta (SIA Notify)
                            break; //nemoj ici dalje

                        string sifrePartnera = "";
                        if (type == "ID")
                            sifrePartnera = Request.Form["primaoc[]"] ?? "";
                        if (type == "DOP")
                            sifrePartnera = Request.Form["tokenizePartner"] ?? "";

                        prima = "";
                        string[] tmp = sifrePartnera.Split(',');
                        List<Primaoc> lstPrimaoci = new List<Primaoc>();
                        foreach (string sifra in tmp) {
                            if (sifra.Trim() != "") {
                                string[] podaci = sifra.Trim().Split('|');
                                Primaoc p = new Primaoc() { Sifra = podaci[0], Naziv = podaci[1] };
                                lstPrimaoci.Add(p);

                                prima += podaci[1] + Environment.NewLine;
                            }
                        }
                        if (lstPrimaoci.Count > 0)
                            primaociJSON = ToJson(lstPrimaoci);
                        break;
                }
                primaociJSON = primaociJSON.Replace(';', ',');
                prima = prima.Replace(';', ',');

                SIALDap.User usr = new SIALDap.User();
                string LDAP_UserName = string.Empty;
                
                //Trazimo korisnika na domeni pomocu polja "domain_logon", ako postoji
                if (!string.IsNullOrEmpty(domainLogon)) {
                    LDAP_UserName = usr.GetFullName(domainLogon);
                }
                
                //U suprotnom, trazimo korisnika na domeni pomocu imena i prezimena
                else if (!string.IsNullOrEmpty(loginName)) {
                    LDAP_UserName = usr.GetFullName(loginName);
                }

                if (!string.IsNullOrEmpty(LDAP_UserName)) {
                    LDAP_UserName = LDAP_UserName.ToLower();
                }

                lblErrorInfo.Text = "Korisnik: " + loginIme + " " + loginPrezime;
                lblErrorInfo.Text += "<br>LDAP Username: " + LDAP_UserName;
                lblErrorInfo.Visible = true;

                Boolean userNameFound = true;

                if (string.IsNullOrEmpty(LDAP_UserName) || string.IsNullOrWhiteSpace(loginIme) || string.IsNullOrWhiteSpace(loginPrezime) || !LDAP_UserName.Contains(ReplaceLetters(loginIme).ToLower()) || !LDAP_UserName.Contains(ReplaceLetters(loginPrezime).ToLower())) {
                    lblError.Visible = true;
                    userNameFound = false;
                }

                string path = "~/Data/";
                if (type == "DOP") {
                    if (language == "EN") {
                        path += "DOPIS_EN_US.doc";
                    }
                    else if (language == "BA") {
                        path += "DOPIS_BS_BA.doc";
                    }
                }
                else if (type == "ID") {
                    path += "INTERNI_DOPIS_BS_BA.doc";
                }

                int rb = mysql.getNextOrdinal(publisher, type);
                mysql.CloseConnection();
                string ordinal = " ";
                if (rb > 0) {
                    ordinal = rb.ToString();
                }
                if (path.Contains(".doc")) {
                    License license = new Aspose.Words.License();
                    license.SetLicense(Server.MapPath("~/Data/Aspose.Words.lic"));
                    Document doc = new Document(Server.MapPath(path));
                    DocumentBuilder builder = new DocumentBuilder(doc);

                    if (builder.MoveToMergeField("DATUM")) {
                        builder.Write(!string.IsNullOrEmpty(date) ? date : " ");
                    }

                    if (builder.MoveToMergeField("IZD")) {
                        builder.Write(!string.IsNullOrEmpty(publisher) ? publisher : " ");
                    }

                    if (builder.MoveToMergeField("RB")) {
                        builder.Write(!string.IsNullOrEmpty(ordinal) ? ordinal : " ");
                    }

                    if (builder.MoveToMergeField("IZD1")) {
                        builder.Write(!string.IsNullOrEmpty(publisher) ? publisher : " ");
                    }

                    if (builder.MoveToMergeField("RB1")) {
                        builder.Write(!string.IsNullOrEmpty(ordinal) ? ordinal : " ");
                    }

                    if (builder.MoveToMergeField("SUBJECT")) {
                        builder.Write(!string.IsNullOrEmpty(subject) ? subject : " ");
                    }

                    if (builder.MoveToMergeField("BODY")) { //13.03.2013. - dodan Body
                        builder.Write(!string.IsNullOrEmpty(body) ? body : " ");
                    }

                    if (builder.MoveToMergeField("PRIMALAC")) { //18.03.2013. - primalac dodan
                        builder.Write(!string.IsNullOrEmpty(prima) ? prima : " ");
                    }

                    if (builder.MoveToMergeField("FUNKCIJA")) {
                        if (language == "EN") {
                            string zanimanjeEN = mysql.GetZanimanjeByLanguage(function);
                            if (!string.IsNullOrEmpty(zanimanjeEN)) {
                                builder.Write(zanimanjeEN);
                            } else {
                                builder.Write(!string.IsNullOrEmpty(function) ? (function.ToLower() == "direktor" ? "D I R E K T O R" : function) : " ");
                            }
                        } else {
                            builder.Write(!string.IsNullOrEmpty(function) ? (function.ToLower() == "direktor" ? "D I R E K T O R" : function) : " ");
                        }
                        
                    }

                    if (builder.MoveToMergeField("IME")) {
                        builder.Write(!string.IsNullOrEmpty(name) ? name : " ");
                    }

                    if (builder.MoveToMergeField("IZD2")) {
                        builder.Write(!string.IsNullOrEmpty(publisher) ? publisher : " ");
                    }
                    if (builder.MoveToMergeField("RB2")) {
                        builder.Write(!string.IsNullOrEmpty(ordinal) ? ordinal : " ");
                    }
                    if (builder.MoveToMergeField("VEZA")) {
                        if (type == "DOP") {
                            builder.Write(!string.IsNullOrEmpty(veza_protokol2) ? veza_protokol2 : " ");
                        }
                        else if (type == "ID") {
                            builder.Write(!string.IsNullOrEmpty(veza_protokol) ? veza_protokol : " ");
                        }
                    }
                    if (builder.MoveToMergeField("POVJERLJIVOST")) {
                        string strPovjerljivost = (language == "EN") ? "PUBLIC" : "JAVNO";
                        switch (povjerljivost) {
                            case "1": strPovjerljivost = (language == "EN") ? "PUBLIC" : "JAVNO"; break;
                            case "2": strPovjerljivost = (language == "EN") ? "INTERNAL - ALL" : "INTERNO - SVI"; break;
                            case "3": strPovjerljivost = (language == "EN") ? "INTERNAL - RESTRICTED" : "INTERNO - OGRANIČENO"; break;
                            case "4": strPovjerljivost = (language == "EN") ? "CONFIDENTIAL" : "POVJERLJIVO"; break;
                        }
                        builder.Write(!string.IsNullOrEmpty(strPovjerljivost) ? strPovjerljivost : " ");
                    }

                    mysql.CloseConnection();
                    mysql.CloseConnection2();

                    string fullPath = type + "_" + publisher + " " + ordinal + "_" + loginIme + " " + loginPrezime + "_" + authorFunction + ".doc";

                    IntranetWS.IntranetService intranet = new IntranetWS.IntranetService();
                    intranet.CreateDocument2(rb, type, subject, JMBG, publisher, fullPath, potpis, veza_protokol, veza_protokol2, primaociJSON, povjerljivost);

                    string savePath = @"\\192.168.42.8\fajlovi\" + type + @"\" + fullPath;
                    doc.Save(savePath);

                    string konacniDomainUser = "";
                    if (userNameFound){ //dodano 19.04.2012

                        konacniDomainUser = (!string.IsNullOrEmpty(domainLogon) ? domainLogon : loginName);

                        //Ukoliko postoji domainLogon, koristiti njega, inace loginName
                        SetDocumentPermissions("SAIRPORT", konacniDomainUser, savePath);
                    }

                    lblLink.Text += "Otvaram dokument..<br /> Ukoliko se dokument ne otvori za 5 sekundi, kliknite <a href=\"sia:2[SEP]" + savePath + "\" >ovdje</a> <br><br>"+
                        "Domain user:" +konacniDomainUser;
                    
                    
                    
                    string script = "otvoriDoc('sia:2[SEP]" + savePath.Replace(@"\",@"\\")  + "');";
                    ScriptManager scriptManager = ScriptManager.GetCurrent(Page);
                    if (scriptManager != null) {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "OpenLocation", script, true);
                    }
                   
                   

                }
            }
            catch (Exception ex) {
                lblLink.Text = "ERROR!!!! "+ex.StackTrace;
            }
        }

        private void SetDocumentPermissions(string ADDomain, string ADUser, string Path) {

            if (File.Exists(Path) == false) {
                return;
            }
            // Remove any inheritable permissions from the path 
            FilePermissions.RemoveInheritablePermissons(Path);

            lblLink.Text += "<br>Setting security rights...<br>";

            // Add the access control entries for the path 
            //FilePermissions.AddFileSecurity(Path, ADDomain + "\\Domain Users", FileSystemRights.Read, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Deny); 
            FilePermissions.AddFileSecurity(Path, ADDomain + "\\" + ADUser, FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow);
            FilePermissions.AddFileSecurity(Path, ADDomain + "\\Domain Admins", FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow);
            FilePermissions.AddFileSecurity(Path, ADDomain + "\\" + ADUser, FileSystemRights.TakeOwnership, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow);

            lblLink.Text += "<br>Security rights for " + ADDomain + "\\" + ADUser+" set!";
            
            

            try {

                string FILE = Path;

                //READ
                var fs = File.GetAccessControl(FILE);
                var sid = fs.GetOwner(typeof(SecurityIdentifier));
                var ntAccount = sid.Translate(typeof(NTAccount));

                //SET
                ntAccount = new NTAccount(ADDomain, ADUser);                
                fs.SetOwner(ntAccount);
                File.SetAccessControl(FILE, fs);                

                //READ AGAIN
                fs = File.GetAccessControl(FILE);
                sid = fs.GetOwner(typeof(SecurityIdentifier));
                ntAccount = sid.Translate(typeof(NTAccount));               

                lblLink.Text += "<br>New owner: " + sid + " " + ntAccount+"<br>";
            }
            catch (InvalidOperationException ex) {
                lblLink.Text += "<br><br><strong>You cannot assign ownership to that user. Either you don't have TakeOwnership permissions, or it is not your user account.</strong>";
                lblLink.Text += "<br>" + ex.Message+"<br>";
            }



        }

        private string ReplaceLetters(string temp) {
            if (!string.IsNullOrEmpty(temp)) {
                return temp
                        .Replace("č", "c")
                        .Replace("ć", "c")
                        .Replace("ž", "z")
                        .Replace("š", "s")
                        .Replace("đ", "d")
                        .Replace("Č", "C")
                        .Replace("Ć", "C")
                        .Replace("Ž", "Z")
                        .Replace("Š", "S")
                        .Replace("Đ", "D");
            }
            return string.Empty;
        }
    }
}
