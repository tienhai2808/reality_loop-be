namespace Infrastructure.Persistence.Seeding.LearningTopics;

internal static class NumberRuleSeedData
{
    internal sealed record Rule(string Language, string Code, string NativeName, string VietnameseName, string EnglishName,
        string VietnameseExplanation, string EnglishExplanation, string? VietnameseNote = null, string? EnglishNote = null);

    internal static readonly Rule[] Rows =
    [
        new("ja", "numbers-basics", "0から10", "Số 0–10 và cách đọc", "Zero to ten and their readings",
            "Học 0–10 trước rồi dùng làm phần ghép số. 0 thường đọc ゼロ, cũng có れい. 4 có よん/し, 7 có なな/しち, 9 có きゅう/く. Bảng dùng よん, なな, きゅう làm cách đọc chính của số đứng riêng. Ví dụ 1 = 一（いち）, 4 = 四（よん）, 7 = 七（なな）, 9 = 九（きゅう）, 10 = 十（じゅう）.",
            "Learn 0–10 as building blocks. Zero is commonly ゼロ, with れい also used. Four has よん/し, seven なな/しち and nine きゅう/く. The table uses よん, なな and きゅう as primary standalone readings. Examples include 1 = 一（いち）, 4 = 四（よん）, 7 = 七（なな）, 9 = 九（きゅう） and 10 = 十（じゅう）.",
            "Khi đi với giờ, ngày hoặc lượng từ, chọn cách đọc theo tổ hợp cụ thể. Âm tiết dài như じゅう cần được giữ đủ độ dài.",
            "Clock times, calendar days and counters have context-specific readings. Preserve long vowels such as the one in じゅう."),
        new("ja", "numbers-teens", "11から19", "Ghép số 11–19", "Forming eleven to nineteen",
            "Ghép 十 với số đơn vị. 11 = 十一（じゅういち）, 12 = 十二（じゅうに）, 15 = 十五（じゅうご）, 18 = 十八（じゅうはち）, 19 = 十九（じゅうきゅう）. Bảng ưu tiên じゅうよん cho 14 và じゅうなな cho 17.",
            "Combine 十 with the units digit. Examples are 11 = 十一（じゅういち）, 12 = 十二（じゅうに）, 15 = 十五（じゅうご）, 18 = 十八（じゅうはち） and 19 = 十九（じゅうきゅう）. The table uses じゅうよん for 14 and じゅうなな for 17."),
        new("ja", "numbers-tens", "20から99", "Hàng chục và số ghép", "Tens and compound numbers",
            "Số hàng chục đứng trước 十, rồi thêm hàng đơn vị. 20 = 二十（にじゅう）, 21 = 二十一（にじゅういち）, 30 = 三十（さんじゅう）, 40 = 四十（よんじゅう）, 99 = 九十九（きゅうじゅうきゅう）.",
            "Place the tens digit before 十, then add any units digit. Thus 20 = 二十（にじゅう）, 21 = 二十一（にじゅういち）, 30 = 三十（さんじゅう）, 40 = 四十（よんじゅう） and 99 = 九十九（きゅうじゅうきゅう）."),
        new("ja", "numbers-hundreds", "百の読み方", "Hàng trăm và biến âm", "Hundreds and sound changes",
            "100 là 百（ひゃく）, không thêm 一 trước 百 trong cách đếm thông thường. Chú ý 300 = 三百（さんびゃく）, 600 = 六百（ろっぴゃく）, 800 = 八百（はっぴゃく）. Các số khác như 200（にひゃく）, 500（ごひゃく）, 900（きゅうひゃく）ghép theo mẫu. Sau hàng trăm, đọc tiếp phần còn lại, như 101 = 百一（ひゃくいち） và 110 = 百十（ひゃくじゅう）.",
            "One hundred is 百（ひゃく）, normally without 一 before 百. Note 300 = 三百（さんびゃく）, 600 = 六百（ろっぴゃく） and 800 = 八百（はっぴゃく）. Other examples include 200（にひゃく）, 500（ごひゃく） and 900（きゅうひゃく）. Add the remaining digits after the hundreds, as in 101 = 百一（ひゃくいち） and 110 = 百十（ひゃくじゅう）."),
        new("ja", "numbers-thousands", "千の読み方", "Hàng nghìn và biến âm", "Thousands and sound changes",
            "1000 là 千（せん）. Chú ý 3000 = 三千（さんぜん） và 8000 = 八千（はっせん）. So sánh 2000（にせん）, 4000（よんせん）, 6000（ろくせん）. Ghép theo thứ tự nghìn, trăm, chục, đơn vị. Dạng thông thường của 1000 dùng 千; 一千 cũng xuất hiện khi cần làm rõ hoặc trong một số cách dùng.",
            "One thousand is 千（せん）. Note 3000 = 三千（さんぜん） and 8000 = 八千（はっせん）. Compare 2000（にせん）, 4000（よんせん） and 6000（ろくせん）. Read thousands, hundreds, tens and units in order. 千 is the usual form for 1000, with 一千 also appearing for clarity or in particular contexts."),
        new("ja", "numbers-large", "万と億", "Số lớn với 万 và 億", "Larger numbers with 万 and 億",
            "Nhóm số lớn theo bốn chữ số. 10000 = 一万（いちまん）, 100000 = 十万（じゅうまん）, 1000000 = 百万（ひゃくまん）, 100000000 = 一億（いちおく）. 万 là mười nghìn, 億 là một trăm triệu. Số ghép thêm phần dư sau đơn vị lớn.",
            "Larger numbers are grouped in units of four digits. Thus 10000 = 一万（いちまん）, 100000 = 十万（じゅうまん）, 1000000 = 百万（ひゃくまん） and 100000000 = 一億（いちおく）. 万 means ten thousand and 億 means one hundred million. Add any remainder after the larger unit."),
        new("de", "numbers-basics", "Null bis zwölf", "Số 0–12", "Zero to twelve",
            "Học riêng null, eins, zwei, drei, vier, fünf, sechs, sieben, acht, neun, zehn, elf, zwölf. Dấu umlaut trong fünf và zwölf là một phần của cách viết. Bảng tra dùng eins khi số 1 đứng riêng.",
            "Learn null, eins, zwei, drei, vier, fünf, sechs, sieben, acht, neun, zehn, elf and zwölf individually. The umlauts in fünf and zwölf are part of the spelling. The table uses eins for standalone 1.",
            "ein- dùng trong các số ghép như einundzwanzig. Trước danh từ, ein còn biến đổi theo giống và cách.",
            "Use ein- in compounds such as einundzwanzig. Before nouns, ein also inflects for gender and case."),
        new("de", "numbers-teens", "Dreizehn bis neunzehn", "Số 13–19", "Thirteen to nineteen",
            "Thường ghép đơn vị với zehn. 13 = dreizehn, 14 = vierzehn, 15 = fünfzehn, 18 = achtzehn, 19 = neunzehn. Hai dạng cần nhớ là 16 = sechzehn và 17 = siebzehn, có phần gốc rút gọn.",
            "Usually combine the units word with zehn. Examples are 13 = dreizehn, 14 = vierzehn, 15 = fünfzehn, 18 = achtzehn and 19 = neunzehn. Remember the shortened stems in 16 = sechzehn and 17 = siebzehn."),
        new("de", "numbers-tens", "Zwanzig bis neunundneunzig", "Hàng chục và thứ tự đọc", "Tens and reading order",
            "Các chục là zwanzig, dreißig, vierzig, fünfzig, sechzig, siebzig, achtzig, neunzig. Số ghép 21–99 đọc đơn vị + und + chục, viết liền. 21 = einundzwanzig, 24 = vierundzwanzig, 99 = neunundneunzig. Chú ý dreißig, sechzig và siebzig.",
            "The tens are zwanzig, dreißig, vierzig, fünfzig, sechzig, siebzig, achtzig and neunzig. Compound numbers from 21 to 99 use units + und + tens, written together. Examples are 21 = einundzwanzig, 24 = vierundzwanzig and 99 = neunundneunzig. Note the forms dreißig, sechzig and siebzig."),
        new("de", "numbers-hundreds", "Hunderterzahlen", "Hàng trăm", "Hundreds",
            "100 có thể là hundert hoặc einhundert. Ghép số với hundert, như zweihundert (200), dreihundert (300), sechshundert (600), achthundert (800). 101 có thể là einhunderteins, 110 là einhundertzehn. Bảng dùng một dạng chính; phần luyện chấp nhận các dạng thay thế đã liệt kê cho mục đó.",
            "One hundred can be hundert or einhundert. Combine a number with hundert, as in zweihundert (200), dreihundert (300), sechshundert (600) and achthundert (800). Examples include einhunderteins (101) and einhundertzehn (110). The table shows a primary form, and practice also accepts the alternatives listed for that item."),
        new("de", "numbers-thousands", "Tausenderzahlen", "Hàng nghìn", "Thousands",
            "1000 có thể là tausend hoặc eintausend. Tiếp tục với zweitausend (2000), dreitausend (3000), achttausend (8000), zehntausend (10000) và hunderttausend (100000). Viết các thành phần số dưới một triệu liền nhau theo cách viết chuẩn thông thường.",
            "One thousand can be tausend or eintausend. Continue with zweitausend (2000), dreitausend (3000), achttausend (8000), zehntausend (10000) and hunderttausend (100000). Number-word components below a million are normally written together."),
        new("de", "numbers-large", "Millionen", "Triệu và số lớn", "Millions and larger values",
            "1000000 là eine Million. Million là danh từ, viết hoa và tách khỏi số đứng trước. Số nhiều là Millionen, như hundert Millionen (100000000). Phân biệt ein trong số ghép và eine trước danh từ Million.",
            "One million is eine Million. Million is a noun, capitalized and written separately from the preceding number. Its plural is Millionen, as in hundert Millionen (100000000). Distinguish ein in compound number words from eine before Million.")
    ];
}
