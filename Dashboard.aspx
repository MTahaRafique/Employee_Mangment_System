<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Employee_Mangment_System.Dashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title> Employee Management System</title>
</head>
<body>

    <form id="form1" runat="server">

        <div class="header">
            Employee Management System 
        </div>

        <div class="container">

            <asp:Button ID="btnDepartment" runat="server" CssClass="btn" Text="Department Module"
                OnClick="btnDepartment_Click" />

            <asp:Button ID="btnEmployee" runat="server" CssClass="btn" Text="Employee Module"
                OnClick="btnEmployee_Click" />

            <asp:Button ID="btnAttendance" runat="server" CssClass="btn" Text="Attendance Module"
                OnClick="btnAttendance_Click" />

            <asp:Button ID="btnSalary" runat="server" CssClass="btn" Text="Salary Module"
                OnClick="btnSalary_Click" />

            <asp:Button ID="btnReports" runat="server" CssClass="btn" Text="Reports Module"
                OnClick="btnReports_Click" />

           
        </div>

    </form>
</body>
</html>


--%>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Employee_Mangment_System.Dashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Employee Management System</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
   <style>/*
    body {
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        margin: 0;
        padding: 0;
        background: linear-gradient(135deg, #f4f6f9, #e9edf3);
        color: #333;
    }

    .header {
        background: linear-gradient(90deg, #2b5876, #4e4376);
        color: #ffffff;
        font-size: 34px;
        font-weight: 600;
        text-align: center;
        padding: 25px 0;
        box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        border-bottom-left-radius: 12px;
        border-bottom-right-radius: 12px;
        letter-spacing: 1px;
    }

    .container {
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        gap: 30px;
        margin: 60px auto;
        max-width: 1000px;
    }

    .btn {
        background-color: #ffffff;
        color: #2b5876;
        border: none;
        padding: 30px 40px;
        font-size: 18px;
        font-weight: 600;
        border-radius: 16px;
        cursor: pointer;
        transition: all 0.3s ease;
        min-width: 220px;
        text-align: center;
        box-shadow: 0 10px 25px rgba(0,0,0,0.12);
        display: flex;
        flex-direction: column;
        align-items: center;
    }

    .btn i {
        font-size: 48px;
        margin-bottom: 15px;
        color: #4e4376;
        transition: all 0.3s ease;
    }

    .btn:hover {
        background-color: #2b5876;
        color: #ffffff;
        transform: translateY(-6px);
        box-shadow: 0 15px 35px rgba(43,88,118,0.35);
    }

    .btn:hover i {
        color: #ffffff;
    }

    @media (max-width: 800px) {
        .container {
            flex-direction: column;
            gap: 25px;
        }

        .btn {
            width: 85%;
        }
    }
*/

/*        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
            background: linear-gradient(135deg, #121212, #1f1f1f);
            color: #ffffff;
        }


        .header {
            background: linear-gradient(90deg, #00F0A8, #00C79C);
            color: white;
            font-size: 36px;
            font-weight: bold;
            text-align: center;
            padding: 30px 0;
            box-shadow: 0 6px 20px rgba(0,0,0,0.5);
            border-bottom-left-radius: 15px;
            border-bottom-right-radius: 15px;
            text-shadow: 1px 1px 3px rgba(0,0,0,0.5);
        }


        .container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 30px;
            margin: 60px auto;
            max-width: 1000px;
        }


        .btn {
            background-color: #1f1f1f;
            color: #00F0A8;
            border: 2px solid #00C79C;
            padding: 30px 40px;
            font-size: 18px;
            font-weight: 600;
            border-radius: 20px;
            cursor: pointer;
            transition: all 0.4s ease;
            min-width: 220px;
            text-align: center;
            box-shadow: 0 8px 25px rgba(0,0,0,0.7);
            display: flex;
            flex-direction: column;
            align-items: center;
        }

            .btn i {
                font-size: 50px;
                margin-bottom: 15px;
                color: #00F0A8;
                transition: all 0.4s ease;
            }

            .btn:hover {
                background-color: #00C79C;
                color: #121212;
                transform: translateY(-7px) scale(1.05);
                box-shadow: 0 12px 35px rgba(0,255,168,0.5);
                border-color: #00F0A8;
            }

                .btn:hover i {
                    color: #121212;
                }


        @media (max-width: 800px) {
            .container {
                flex-direction: column;
                gap: 25px;
            }

            .btn {
                width: 80%;
            }
        }*/
/*
<style>*/
    /* BODY & HEADER remain same as your green theme */
    body {
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        margin: 0;
        padding: 0;
        background: linear-gradient(135deg, #0f1f1b, #1f2f27); /* dark green background */
        color: #c0f0d6; /* light green text */
        transition: all 0.5s ease;
    }

    .header {
        background: linear-gradient(90deg, #00F0A8, #00C79C);
        color: #121212;
        font-size: 36px;
        font-weight: bold;
        text-align: center;
        padding: 30px 0;
        box-shadow: 0 6px 20px rgba(0,0,0,0.5);
        border-bottom-left-radius: 15px;
        border-bottom-right-radius: 15px;
        text-shadow: 1px 1px 3px rgba(0,0,0,0.5);
        position: relative;
        overflow: hidden;
    }

    .header::after {
        content: '';
        position: absolute;
        top: 0;
        left: -75%;
        width: 50%;
        height: 100%;
        background: linear-gradient(120deg, rgba(255,255,255,0.15), rgba(255,255,255,0.4), rgba(255,255,255,0.15));
        transform: skewX(-25deg);
        animation: shine 3s infinite;
    }

    @keyframes shine {
        0% { left: -75%; }
        100% { left: 125%; }
    }

    .container {
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        gap: 30px;
        margin: 60px auto;
        max-width: 1000px;
    }

    /* DARK THEME BUTTONS */
    .btn {
        background-color: #1b1b1b; /* dark button background */
        color: #00F0A8; /* neon green text to match theme */
        border: 2px solid #00C79C; /* border highlights hover color */
        padding: 30px 40px;
        font-size: 18px;
        font-weight: 600;
        border-radius: 20px;
        cursor: pointer;
        transition: all 0.4s ease;
        min-width: 220px;
        text-align: center;
        box-shadow: 0 8px 25px rgba(0,0,0,0.8);
        display: flex;
        flex-direction: column;
        align-items: center;
    }

    .btn i {
        font-size: 50px;
        margin-bottom: 15px;
        color: #00F0A8;
        transition: all 0.4s ease;
    }

    /*.btn:hover {
        background-color: #00C79C;*/ /* hover turns neon green */
        /*color: #121212;
        transform: translateY(-7px) scale(1.05);
        box-shadow: 0 12px 35px rgba(0,255,168,0.5);
        border-color: #00F0A8;
    }*/

    .btn:hover i {
        color: #121212;
    }

    @media (max-width: 800px) {
        .container {
            flex-direction: column;
            gap: 25px;
        }

        .btn {
            width: 80%;
        }
    }
</style>

 
</head>
<body>

    <form id="form1" runat="server">

        <div class="header">
            Employee Management System 
        </div>

        <div class="container">

            <asp:Button ID="btnEmployee" runat="server" CssClass="btn" Text="&#xf007; Employee"
                OnClick="btnEmployee_Click" />

            <asp:Button ID="btnDepartment" runat="server" CssClass="btn" Text="&#xf1ad; Department"
                OnClick="btnDepartment_Click" />

            <asp:Button ID="btnAttendance" runat="server" CssClass="btn" Text="&#xf133; Attendance"
                OnClick="btnAttendance_Click" />

            <asp:Button ID="btnSalary" runat="server" CssClass="btn" Text="&#xf0d6; Salary"
                OnClick="btnSalary_Click" />

            <asp:Button ID="btnReports" runat="server" CssClass="btn" Text="&#xf201; Reports"
                OnClick="btnReports_Click" />

        </div>

    </form>
</body>
</html>

