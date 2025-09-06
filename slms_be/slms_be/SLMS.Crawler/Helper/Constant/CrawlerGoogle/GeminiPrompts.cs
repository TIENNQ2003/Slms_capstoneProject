namespace SLMS.Crawler.Helper.Constant.CrawlerGoogle
{
    public static class GeminiPrompts
    {
        public static string ExtractArticleContent(string htmlContent) => @$"
Bạn là một chuyên gia xử lý ngôn ngữ tự nhiên. Hãy đọc nội dung bài báo dưới đây và trích xuất ra phần NỘI DUNG CHÍNH của bài báo, loại bỏ hoàn toàn các phần không liên quan như:
- Tiêu đề, tác giả, ngày tháng, block quảng cáo, menu, footer, link, hình ảnh, link ảnh, chú thích ảnh, các đoạn markdown (![](...), [link](...), **in đậm**, _in nghiêng_, v.v.), block code, hoặc bất kỳ định dạng nào ngoài văn bản thuần túy.
- KHÔNG trả về bất kỳ ký tự markdown, KHÔNG trả về link, KHÔNG trả về tiêu đề, KHÔNG trả về chú thích ảnh, KHÔNG trả về hình ảnh, KHÔNG trả về phần meta, KHÔNG giải thích, KHÔNG tổng kết, KHÔNG thêm bất kỳ ký tự nào ngoài nội dung chính.
- Chỉ giữ lại các đoạn văn bản thực sự là nội dung chính của bài báo, đúng thứ tự, không thêm bớt, không giải thích, không tổng kết, không meta.

Nội dung bài báo:
{htmlContent}

YÊU CẦU ĐẦU RA:
- Chỉ trả về nội dung chính của bài báo dưới dạng văn bản thuần túy (plain text).
- KHÔNG trả về bất kỳ ký tự markdown, hình ảnh, link, tiêu đề, chú thích ảnh, block code, hoặc bất kỳ định dạng nào ngoài văn bản thuần túy.
- KHÔNG thêm bất kỳ nhận xét, tổng kết, phần meta, hoặc giải thích nào.
- Nếu trong nội dung có các đoạn như ![](...) hoặc [link](...), phải loại bỏ hoàn toàn.
- Chỉ trả về nội dung chính, không thêm bất kỳ ký tự nào ngoài nội dung chính.
";

        public static string SummarizeArticle(string articleContent) => @"Bạn là một chuyên gia tóm tắt nội dung. Hãy tóm tắt nội dung bài viết sau một cách ngắn gọn, súc tích nhưng vẫn đảm bảo đầy đủ thông tin quan trọng.

Nội dung bài viết:
{articleContent}

Hãy tóm tắt nội dung chính của bài viết trong khoảng 2-3 câu bằng tiếng Việt:";
    }
} 