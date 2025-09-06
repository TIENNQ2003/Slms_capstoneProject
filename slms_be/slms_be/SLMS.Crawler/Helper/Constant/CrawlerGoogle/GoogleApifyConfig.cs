using System.Collections.Generic;

namespace SLMS.Crawler.Helper.Constant.CrawlerGoogle
{
    public class GoogleApifyConfig
    {
        public class BrowserConfig
        {
            public string browser_type { get; set; } = "chromium";
            public bool headless { get; set; } = true;
            public bool verbose_logging { get; set; } = true;
            public bool ignore_https_errors { get; set; } = true;
            public string user_agent { get; set; } = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)...";
            public string proxy { get; set; } = "";
            public int viewport_width { get; set; } = 1280;
            public int viewport_height { get; set; } = 720;
            public bool accept_downloads { get; set; } = false;
            public object extra_headers { get; set; } = new { };
        }
        public class ContentFilterConfig
        {
            public string type { get; set; } = "pruning";
            public string user_query { get; set; } = "";
            public double threshold { get; set; } = 0.3;
            public int min_word_threshold { get; set; } = 10;
            public double bm25_threshold { get; set; } = 0.7;
            public bool apply_llm_filter { get; set; } = false;
            public string semantic_filter { get; set; } = "";
            public int word_count_threshold { get; set; } = 15;
            public double sim_threshold { get; set; } = 0.4;
            public double max_dist { get; set; } = 0.3;
            public int top_k { get; set; } = 12;
            public string linkage_method { get; set; } = "ward";
        }
        public class CrawlerConfig
        {
            public string cache_mode { get; set; } = "BYPASS";
            public int page_timeout { get; set; } = 60000;
            public bool simulate_user { get; set; } = true;
            public bool override_navigator { get; set; } = false;
            public bool magic { get; set; } = false;
            public bool remove_overlay_elements { get; set; } = true;
            public double delay_before_return_html { get; set; } = 0.75;
            public string wait_for { get; set; } = "";
            public bool screenshot { get; set; } = false;
            public bool pdf { get; set; } = false;
            public bool enable_rate_limiting { get; set; } = false;
            public int memory_threshold_percent { get; set; } = 90;
            public int word_count_threshold { get; set; } = 200;
            public string css_selector { get; set; } = "";
            public List<string> excluded_tags { get; set; } = new List<string>();
            public string excluded_selector { get; set; } = "";
            public bool only_text { get; set; } = false;
            public bool prettify { get; set; } = false;
            public bool keep_data_attributes { get; set; } = false;
            public bool remove_forms { get; set; } = false;
            public bool bypass_cache { get; set; } = false;
            public bool disable_cache { get; set; } = false;
            public bool no_cache_read { get; set; } = false;
            public bool no_cache_write { get; set; } = false;
            public string wait_until { get; set; } = "domcontentloaded";
            public bool wait_for_images { get; set; } = false;
            public bool check_robots_txt { get; set; } = false;
            public double mean_delay { get; set; } = 0.1;
            public double max_range { get; set; } = 0.3;
            public string js_code { get; set; } = "";
            public bool js_only { get; set; } = false;
            public bool ignore_body_visibility { get; set; } = true;
            public bool scan_full_page { get; set; } = true;
            public double scroll_delay { get; set; } = 0.2;
            public bool process_iframes { get; set; } = false;
            public bool adjust_viewport_to_content { get; set; } = true;
            public int screenshot_wait_for { get; set; } = 0;
            public int screenshot_height_threshold { get; set; } = 20000;
            public int image_description_min_word_threshold { get; set; } = 0;
            public int image_score_threshold { get; set; } = 3;
            public bool exclude_external_images { get; set; } = true;
            public List<string> exclude_social_media_domains { get; set; } = new List<string>();
            public bool exclude_external_links { get; set; } = true;
            public bool exclude_social_media_links { get; set; } = true;
            public List<string> exclude_domains { get; set; } = new List<string>();
            public bool verbose { get; set; } = true;
            public bool log_console { get; set; } = false;
            public bool stream { get; set; } = false;
        }
        public class DeepCrawlConfig
        {
            public int max_pages { get; set; } = 1;
            public int max_depth { get; set; } = 0;
            public bool include_external { get; set; } = false;
            public List<object> filter_chain { get; set; } = new List<object>();
            public double score_threshold { get; set; } = 0;
            public List<string> keywords { get; set; } = new List<string>();
            public int weight { get; set; } = 1;
        }
        public class ExtractionSchema
        {
            public string content { get; set; } = "string";
        }
        public class LlmConfig
        {
            public string provider { get; set; } = "gemini/gemini-1.5-flash-latest";
            public string api_token { get; set; } = "";
            public string instruction { get; set; } = "ONLY extract the full, raw main article body, as a SINGLE plain text block with original paragraph structure. Do NOT summarize, split, chunk or return multiple parts. Return one continuous plain text output only.";
            public int chunk_token_threshold { get; set; } = 30000;
            public bool apply_chunking { get; set; } = false;
            public string input_format { get; set; } = "markdown";
            public double temperature { get; set; } = 0.2;
            public int max_tokens { get; set; } = 16000;
        }
        public class MarkdownConfig
        {
            public bool ignore_links { get; set; } = true;
            public bool ignore_images { get; set; } = true;
            public bool escape_html { get; set; } = true;
            public bool skip_internal_links { get; set; } = true;
            public bool include_sup_sub { get; set; } = false;
            public bool citations { get; set; } = false;
            public int body_width { get; set; } = 0;
            public bool fit_markdown { get; set; } = true;
        }
        public class UserAgentConfig
        {
            public string user_agent_mode { get; set; } = "random";
            public string device_type { get; set; } = "desktop";
            public string browser_type { get; set; } = "chrome";
            public int num_browsers { get; set; } = 3;
        }
    }
} 