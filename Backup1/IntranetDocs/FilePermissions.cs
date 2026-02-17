using System.IO; 
using System.Security.AccessControl; 

namespace IntranetDocs {
    public static class FilePermissions {
        public static void AddFileSecurity(string FileName, string Account, FileSystemRights Rights, InheritanceFlags Inheritance, PropagationFlags Propogation, AccessControlType ControlType) { 
            FileInfo fInfo = new FileInfo(FileName); 
            FileSecurity fSecurity = fInfo.GetAccessControl(); 
            fSecurity.AddAccessRule(new FileSystemAccessRule(Account, Rights, Inheritance, Propogation, ControlType)); 
            fInfo.SetAccessControl(fSecurity); 
        } 


        public static void RemoveFileSecurity(string FileName, string Account, FileSystemRights Rights, AccessControlType ControlType) {
            FileInfo fInfo = new FileInfo(FileName); 
            FileSecurity fSecurity = fInfo.GetAccessControl(); 
            fSecurity.RemoveAccessRule(new FileSystemAccessRule(Account, Rights, ControlType)); 
            fInfo.SetAccessControl(fSecurity); 
        } 

        public static void RemoveInheritablePermissons(string FileName) { 
            FileInfo fInfo = new FileInfo(FileName); 
            FileSecurity fSecurity = fInfo.GetAccessControl(); 
            // Add the FileSystemAccessRule to the security settings. 
            const bool IsProtected = true; 
            const bool PreserveInheritance = false; 
            fSecurity.SetAccessRuleProtection(IsProtected, PreserveInheritance); 
            // Set the new access settings. 
            fInfo.SetAccessControl(fSecurity); 
        } 
    } 
}
