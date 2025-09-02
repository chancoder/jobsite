<%@ page language="C#" autoeventwireup="true" inherits="PayPal_Post, JobSite.Website" theme="default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Make a payment</title>
</head>
<body>
	<data:PayPalJobPaymentForm runat="server" id="PayPalJobPaymentForm1" Visible="false" />

	<script type="text/javascript" language="javascript">
	document.forms["payPalForm"].submit();
	</script>
</body>
</html>
