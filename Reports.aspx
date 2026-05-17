<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="Employee_Mangment_System.Reports" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Reports </title>
    <style>
/* Body & Background */
body {
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    margin: 0;
    padding: 50px;
    background: linear-gradient(135deg, #0d1117, #1a1a1a);
    color: #ffffff;
}

/* Reports Header Styled Like Dashboard */
h2 {
    font-size: 40px;
    font-weight: bold;
    text-align: center;
    margin: 0;
    color: white;
    text-shadow: 4px 4px 10px rgba(0,0,0,0.6);

    /* Header Block */
    background: linear-gradient(90deg, #00F0A8, #00C79C);
    padding: 35px 0;
    border-radius: 12px 12px 12px 12px;
    width: 100%;
    display: block;

    /* Shadow for depth */
    box-shadow: 0 6px 20px rgba(0,255,168,0.4);
}


/* Section Headers */
h3 {
    color: #00F0A8;
    margin-bottom: 5px;
    text-shadow: 1px 1px 3px rgba(0,0,0,0.5);
}

/* Buttons */
.btn {
    background-color: #00F0A8;
    border: none;
    color: #121212;
    font-weight: bold;
    padding: 10px 18px;
    border-radius: 10px;
    cursor: pointer;
    transition: all 0.3s ease;
    margin: 10px 0;
}
.btn:hover {
    background-color: #00C79C;
    transform: translateY(-3px) scale(1.05);
    box-shadow: 0 6px 20px rgba(0,255,168,0.5);
}

/* TextBoxes */
.text-style {
    padding: 8px 12px;
    border-radius: 8px;
    border: 1px solid #00F0A8;
    background-color: #121212;
    color: #ffffff;
    margin-right: 10px;
    min-width: 150px;
}

/* GridView styling */
.grid-style {
    width: 100%;
    border-collapse: collapse;
    margin-bottom: 30px;
    background-color: #1f1f1f;
    box-shadow: 0 6px 20px rgba(0,0,0,0.7);
    border-radius: 12px;
    overflow: hidden;
}
.grid-style th {
    background-color: #00F0A8;
    color: #121212;
    padding: 10px;
    text-align: left;
}
.grid-style td {
    padding: 10px;
    border-bottom: 1px solid #2a2a2a;
}
.grid-style tr:hover {
    background-color: #00C79C;
    color: #121212;
    transition: 0.3s;
}

/* Responsive */
@media (max-width: 900px) {
    .text-style, .btn {
        width: 100%;
        margin-bottom: 10px;
    }
}
</style>



</head>
<body>
    <form id="form1" runat="server">
        <h2>Reports </h2>

        <h3>Employees</h3>
        <asp:GridView ID="gvEmpReport" runat="server" AutoGenerateColumns="False" Width="1032px">
            <Columns>
                <asp:BoundField DataField="EmpID" HeaderText="ID" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
            </Columns>
        </asp:GridView>

        <hr />

        <h3>Attendance (Filter by Date)</h3>
        Date:
        <asp:TextBox ID="txtRptDate" runat="server" Text='<%# DateTime.Now.ToString("yyyy-MM-dd") %>' />
        <asp:Button ID="btnLoadAttendance" runat="server" Text="Load" CssClass="btn" OnClick="btnLoadAttendance_Click" />
        <asp:GridView ID="gvAttendanceReport" runat="server" AutoGenerateColumns="False" Width="946px">
            <Columns>
                <asp:BoundField DataField="AttID" HeaderText="ID" />
                <asp:BoundField DataField="Name" HeaderText="Employee" />
                <asp:BoundField DataField="AttDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>

        <hr />

        <h3>Salary Records</h3>
        <asp:GridView ID="gvSalaryReport" runat="server" AutoGenerateColumns="False" Width="1032px">
            <Columns>
                <asp:BoundField DataField="SalaryID" HeaderText="ID" />
                <asp:BoundField DataField="Name" HeaderText="Employee" />
                <asp:BoundField DataField="BasicSalary" HeaderText="Basic" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="Allowance" HeaderText="Allowance" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="Deduction" HeaderText="Deduction" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="NetSalary" HeaderText="Net" DataFormatString="{0:N2}" />
            </Columns>
        </asp:GridView>

        <asp:Button ID="btnBack" runat="server" Text="Back to Dashboard" CssClass="btn" OnClick="btnBack_Click" />
    </form>
</body>
</html>

