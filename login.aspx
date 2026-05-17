<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="Employee_Mangment_System.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>

<style>
    body {
        font-family: 'Segoe UI', sans-serif;
        background: linear-gradient(135deg, #000 40%, #5A9F68 140%);
        margin: 0;
        padding: 0;
        display: flex;
        justify-content: center;
        align-items: center;
        height: 100vh;
        color: white;
    }

    h1 {
        text-align: center;
        margin-bottom: 15px;
        color: white;
        font-size: 28px;
        font-weight: bold; 
        letter-spacing: 1px;
        text-shadow: 0 2px 10px rgba(0,0,0,0.6);
    }

    .login-box {
        width: 380px;
        background: rgba(0, 0, 0, 0.8);
        padding: 35px 35px;
        border-radius: 12px;
        border: 1px solid rgba(90,159,104,0.4);
        box-shadow: 0 8px 25px rgba(0,0,0,0.6);
        backdrop-filter: blur(6px);
    }

    .login-box h2 {
        text-align: center;
        margin-bottom: 25px;
        color: #5A9F68;
        font-weight: 600;
        font-size: 22px;
    }

    .input-field {
        margin-bottom: 18px;
        display: flex;
        flex-direction: column;
    }

    .input-field input {
        padding: 12px;
        border: 1px solid #5A9F68;
        background: #0d0d0d;
        color: #fff;
        border-radius: 6px;
        font-size: 15px;
        transition: 0.3s ease;
    }

    .input-field input:focus {
        outline: none;
        border-color: #7bc789;
        box-shadow: 0 0 8px #5A9F68;
        background: #111;
    }

    .btn-login {
        width: 100%;
        padding: 12px;
        background: #5A9F68;
        color: #000;
        border: none;
        border-radius: 6px;
        cursor: pointer;
        font-size: 17px;
        font-weight: bold;
        letter-spacing: 0.5px;
        transition: 0.3s ease;
    }

    .btn-login:hover {
        background: #72c184;
        box-shadow: 0 0 12px #5A9F68;
    }

    .validator {
        color: #ff6767;
        font-size: 12px;
        margin-top: 3px;
    }
</style>

</head>

<body>
    <form id="form1" runat="server">
        
        <h1>Employee Management System</h1>

        <div class="login-box">
            <h1>Login</h1>

            <div class="input-field">
                <asp:TextBox ID="TextBox1" runat="server" Placeholder="Username"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="TextBox1" ErrorMessage="Username is required"
                    CssClass="validator"></asp:RequiredFieldValidator>
            </div>

            <div class="input-field">
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                    ControlToValidate="TextBox2" ErrorMessage="Password is required"
                    CssClass="validator"></asp:RequiredFieldValidator>
            </div>
            <asp:Label ID="lblError" runat="server" Text="" ForeColor="Red" 
           Font-Size="14px" Style="margin-bottom:10px; display:block;"></asp:Label>
            <asp:Button ID="Button1" runat="server" Text="Sign In" CssClass="btn-login" OnClick="Button1_Click" />

        </div>

    </form>
</body>
</html>--%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="Employee_Mangment_System.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>

<style>
    body {
        margin: 0;
        padding: 0;
        font-family: 'Segoe UI', sans-serif;
        background: #EDEDED; /* light grey sides */
        height: 100vh;
        display: flex;
        justify-content: center;
        align-items: center;
    }

    /* TOP GREEN HEADER */
   /* TOP GREEN HEADER — FIXED HEIGHT */
.top-bar {
    width: 100%;
    height: 220px;       /* reduced height */
    background: #009879;
    position: absolute;
    top: 0;
    left: 0;
    border-bottom-left-radius: 20px;
    border-bottom-right-radius: 20px;
}

/* LOGIN CARD — FIXED SPACING FROM TOP */
.login-card {
    width: 480px;
    background: #ffffff;
    padding: 45px 40px;
    border-radius: 15px;
    box-shadow: 0px 6px 25px rgba(0,0,0,0.15);
    text-align: center;

    margin-top: 160px;     /* increased so it sits below green bar */
    z-index: 5;            /* ensures card stays in front */
    position: relative;
}


    .login-card h2 {
        font-size: 26px;
        font-weight: bold;
        color: #333;
        margin-top: 10px;
        margin-bottom: 30px;
        display: flex;
        align-items: center;
        justify-content: center;
        gap: 10px;
    }

    /* Purple User Icon */
    .login-card h2 i {
        color: #4B0082;
        font-size: 30px;
    }

    /* LABELS */
    label {
        font-weight: bold;
        font-size: 13px;
        color: #333;
        display: block;
        text-align: left;
        margin-bottom: 5px;
    }

    .input-box {
        width: 100%;
        margin-bottom: 20px;
    }

    /* TEXTBOX STYLE */
    .input-box input {
        width: 100%;
        padding: 12px;
        border: 1px solid #CFCFCF;
        border-radius: 8px;
        background: #fff;
        font-size: 16px;
        color: #333;
    }

    /* Forgot Password */
    .forgot a {
        color: #009879;
        font-size: 14px;
        text-decoration: none;
    }

    .forgot a:hover {
        text-decoration: underline;
    }

    /* Sign In Button */
    .btn-login {
        width: 100%;
        padding: 14px;
        background: #009879;
        color: white;
        border: none;
        border-radius: 8px;
        font-size: 17px;
        font-weight: bold;
        cursor: pointer;
        margin-top: 25px;
    }

    .btn-login:hover {
        background: #007f66;
        transition: 0.2s;
    }

    /* Validation text */
    .validator, #lblError {
        color: red;
        font-size: 13px;
        display: block;
        margin-top: 5px;
        text-align: left;
    }

</style>

</head>

<body>

    <div class="top-bar"></div>

    <form id="form1" runat="server">
        <div class="login-card">
             <div class="header "> <h2 style="color:blanchedalmond">
     Employee Management System </h2>
 </div>
            <h1><i class="fa fa-user"></i>👤Sign In</h1>

            <div class="input-box">
                <label>USERNAME</label>
                <asp:TextBox ID="TextBox1" runat="server" Placeholder="Username"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="TextBox1" ErrorMessage="Username is required"
                    CssClass="validator"></asp:RequiredFieldValidator>
            </div>

            <div class="input-box">
                <label>PASSWORD</label>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                    ControlToValidate="TextBox2" ErrorMessage="Password is required"
                    CssClass="validator"></asp:RequiredFieldValidator>
            </div>
            <asp:Label ID="lblError" runat="server"></asp:Label>

            <asp:Button ID="Button1" runat="server" Text="SIGN IN" CssClass="btn-login" OnClick="Button1_Click" />

        </div>

    </form>

</body>
</html>

