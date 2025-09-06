using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Helper.Constant.Email {
    public static class EmailTemplates {

        public const string NegativeSentimentSubject = "Cảnh báo: Phát hiện bài viết tiêu cực trong chuyên đề: \"{0}\"";

        public static readonly string NegativeSentimentBody = @"
<html>
<body style='font-family: Arial, sans-serif; color: #333;'>
    <p>Xin chào {0}, </p>

    <p>
        Hệ thống vừa hoàn tất quá trình thu thập dữ liệu cho chuyên đề 
        <strong>""{1}""</strong> vào lúc 
        <strong>{2}</strong>.
    </p>

    <p>
        Trong số các bài viết được thu thập, chúng tôi phát hiện 
        <strong style='color: red;'>{3} bài viết có cảm xúc tiêu cực</strong>.
    </p>

    <p>
        Vui lòng truy cập hệ thống để xem chi tiết và có hướng xử lý kịp thời.<br/>
         <a href='{4}' target='_blank'>Truy cập hệ thống</a>
    </p>

    <p>
        Trân trọng,<br/>
        <strong>Hệ thống SLMS</strong>
    </p>
</body>
</html>";
    }

}
