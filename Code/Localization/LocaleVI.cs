// <copyright file="LocaleVI.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleVI.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleVI : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Công trình đặc trưng chân thực)", // 0

            // Tabs
            "Thao tác", // 1
            "Giới thiệu", // 2

            // Groups
            "Thưởng từ công trình đặc trưng", // 3
            "Mở khóa công trình đặc trưng", // 4
            "Đặt công trình", // 5
            "Thành phố hiện tại", // 6
            "Thông tin", // 7
            "Gỡ lỗi / Nhật ký", // 8

            // Signature Bonuses
            "Thưởng toàn thành phố", // 9
            "• <Chỉ bản đầu tiên> **(mặc định)** = một nguồn thưởng toàn thành phố cho mỗi loại công trình độc đáo hoặc đặc trưng.\n• <Không có thưởng toàn thành phố> = tắt thưởng chung toàn thành phố từ các công trình này. Sức hút tính riêng.\n• <Cộng dồn mặc định> = mọi bản sao đã đặt đều tính.\nLưu ý: <chữ thưởng màu xanh> vẫn hiện dù tắt thưởng vì là một phần mô tả công trình.\nXem số lượng ở **Trạng thái** hoặc chỉ số điều chỉnh thực tế ở **Giới thiệu > Ghi báo cáo trạng thái vào nhật ký**.", // 10
            "Chỉ bản đầu tiên", // 11
            "Không có thưởng toàn thành phố", // 12
            "Cộng dồn mặc định", // 13

            // Independent city-wide Attractiveness
            "Sức hút toàn thành phố", // 14
            "Một quy tắc sức hút toàn thành phố cho **tất cả** công trình độc đáo và đặc trưng, bất kể phân khu.\n• <Chỉ bản đầu tiên> **(mặc định)** = một thưởng sức hút toàn thành phố cho mỗi loại đủ điều kiện.\n• <Cộng dồn mặc định> = mỗi bản sao đóng góp thưởng sức hút toàn thành phố.\n• <Không có thưởng sức hút> = bỏ qua sức hút toàn thành phố từ các công trình đủ điều kiện.\n**Sức hút thu hút du khách.** Sức hút riêng của mỗi công trình không đổi.\nLưu ý: <chữ thưởng màu xanh> vẫn hiện dù tắt thưởng vì là một phần mô tả công trình.", // 15
            "Theo cài đặt toàn thành phố", // 16
            "Chỉ bản đầu tiên", // 17
            "Cộng dồn mặc định", // 18
            "Không có thưởng sức hút", // 19

            // Nearby Signature effects
            "Hiệu ứng lân cận", // 20
            "• <Hiệu ứng mặc định> **(mặc định)** = Mọi bản sao đủ điều kiện của công trình độc đáo hoặc đặc trưng giữ hiệu ứng lân cận.\n• <Chỉ bản đầu tiên> = mỗi loại chỉ một bản.\n• <Không có hiệu ứng xung quanh> = tắt hiệu ứng thông thường, không tắt tác động xấu từ nhà bỏ hoang.\n**Độ hấp dẫn riêng** không đổi.", // 21
            "Hiệu ứng mặc định", // 22
            "Chỉ bản đầu tiên", // 23
            "Không có hiệu ứng xung quanh", // 24

            // Signature Unlocks
            "Mở khóa mọi công trình đặc trưng", // 25
            "**BẬT** = mở khóa công trình đặc trưng không cần đạt yêu cầu dân số, phân khu hay tiến trình khác.\n**TẮT** (mặc định) = tiến trình thông thường.\n**Quan trọng:** chỉ mở khóa <công trình đặc trưng>.\nCác công trình dịch vụ độc đáo khác như Trụ sở Cảnh sát hoặc Cục Tình báo Trung ương vẫn cần <điểm phát triển> trong cây tiến trình của trò chơi.", // 26
            "Ẩn thông báo mở khóa hàng loạt của RSB", // 27
            "**BẬT** (mặc định) = ẩn thông báo khi RSB mở khóa tất cả công trình đặc trưng.\n- Thông báo mở khóa bình thường của trò chơi vẫn có thể xuất hiện, ví dụ khi bắt đầu ở mốc phát triển cao hơn.\n- Tùy chọn ẩn toàn bộ được ưu tiên. Lựa chọn của bạn vẫn được lưu.", // 28

            // Multiple Unique
            "Cho phép nhiều bản sao", // 29
            "**BẬT (mặc định)** = đặt nhiều bản sao của mọi công trình được trò chơi đánh dấu độc đáo, kể cả công trình đặc trưng.\n**TẮT** = khôi phục giới hạn một bản mỗi thành phố nếu có thể. <Anarchy> cũng có thể ảnh hưởng việc đặt công trình.", // 30
            "Hiện rõ công trình khi đặt", // 31
            "**BẬT (mặc định)** = <nhìn rõ công trình>: không tự làm tối, hiện bản đồ màu hoặc mở bảng thông tin khi đặt công trình độc đáo hoặc đặc trưng.\n**TẮT** = trở về cách hiển thị tự động bình thường.\nBạn vẫn có thể tự mở bảng thông tin bất cứ lúc nào. <Toggle Overlays> được ưu tiên.", // 32

            // Status
            "Quy tắc đặt công trình độc đáo", // 33
            "**Cho phép nhiều bản sao** = Bỏ giới hạn một công trình mỗi thành phố.\n**Mỗi loại một công trình** = Áp dụng giới hạn bình thường.\n<Anarchy> cũng có thể độc lập cho phép nhiều bản sao.\n**Vẫn cho phép đặt nhiều bản sao** = Giới hạn vẫn bị tắt. Có thể do mod khác, nhưng chưa xác định nguyên nhân.\nQuy tắc đặt công trình không cho biết phần thưởng toàn thành phố nào đang hoạt động.", // 34
            "Công trình đặc trưng", // 35
            "**Đã xây** = tổng công trình đặc trưng.\n**Loại** = số kiểu công trình khác nhau.\n<Bản thêm> = bản sau công trình đầu mỗi loại.\nGồm cả công trình không có thưởng toàn thành phố.", // 36
            "Thưởng toàn thành phố từ công trình đặc trưng", // 37
            "**Đang hoạt động / Tổng** = nguồn thưởng toàn thành phố của công trình đặc trưng được tính theo quy tắc nhóm / tìm thấy trong thành phố.\n<chặn> = nguồn bị loại theo quy tắc nhóm, không phải mọi công trình thêm.\n**Sức hút độc lập:** nguồn bị chặn vẫn có thể góp sức hút nếu quy tắc cho phép.\nHiệu ứng xung quanh và sức hút riêng của công trình tính riêng.", // 38
            // Other Unique city-wide bonuses
            "Thưởng toàn thành phố từ công trình độc đáo khác", // 39
            "Thưởng toàn thành phố từ công trình độc đáo không phải công trình đặc trưng, như tòa thị chính.\n**Đang hoạt động / Tổng** = nguồn được tính theo quy tắc nhóm / tìm thấy.\n<chặn> = nguồn bị loại theo quy tắc. Không tính dịch vụ thông thường không độc đáo.", // 40
            // Redundant mods
            "Phát hiện mod trùng chức năng", // 41
            "**Không có** = không phát hiện mod quen thuộc nào có cùng chức năng đặt nhiều công trình độc đáo.\n<Anarchy> tương thích nên không liệt kê.\nGỡ các mod cho phép đặt vô hạn công trình độc đáo khác để tránh trùng chức năng.", // 42
            // Localized Status values (not translated in log reports)
            "Chưa tải thành phố", // 43
            "Đang tải…", // 44
            "Hãy tải thành phố để xem trạng thái", // 45
            "Cho phép nhiều bản sao", // 46
            "Anarchy cho phép nhiều bản sao", // 47
            "Vẫn cho phép đặt nhiều bản sao", // 48
            "Mỗi loại một công trình", // 49
            "Quy tắc đặt công trình không đồng nhất", // 50
            "Đã xây {0} | {1} loại | {2} bản sao thêm", // 51
            "Hoạt động {0}/{1} | chặn {2}", // 52
            "Không có", // 53

            // About
            "Mod", // 54
            "Tên hiển thị của mod này.", // 55
            "Phiên bản", // 56
            "Phiên bản mod đã cài và loại bản dựng.", // 57
            "Ghi báo cáo trạng thái vào nhật ký", // 58
            "Ghi số lượng công trình đặc trưng hiện tại, phần thưởng toàn thành phố và hiệu ứng lân cận vào nhật ký.\nKhông thay đổi cài đặt hoặc hiệu ứng.\nHãy tải thành phố trước.", // 59
            "So sánh các chế độ phần thưởng vào nhật ký", // 60
            "Dùng để gỡ lỗi:\nTạm thời thử tất cả chế độ phần thưởng toàn thành phố và hiệu ứng lân cận khi trò chơi đang tạm dừng trong Tùy chọn.\nSau đó áp dụng lại các chế độ bạn đã chọn.\nKết quả được ghi vào nhật ký mod.\nHãy tải thành phố trước.", // 61
            "Mở nhật ký", // 62
            "Mở tệp nhật ký của mod hoặc thư mục nhật ký nếu tệp không có.", // 63

            // ---- New in v0.9.0 ----
            "Trạng thái", // 64
            "Công trình độc đáo khác", // 65
            "Nhà ở toàn thành phố", // 66
            "Thưởng toàn thành phố từ công trình đặc trưng **nhà ở**. Phân khu của công trình quyết định quy tắc.\n• <Chỉ bản đầu tiên> **(mặc định)** = một thưởng toàn thành phố cho mỗi loại công trình đặc trưng.\n• <Không có thưởng toàn thành phố> = không có thưởng từ công trình đặc trưng nhà ở.\n• <Cộng dồn mặc định> = mỗi bản sao đã đặt cộng thưởng của nó.\nLưu ý: <chữ thưởng màu xanh> vẫn hiện dù tắt thưởng vì là một phần mô tả công trình.", // 67
            "Thương mại toàn thành phố", // 68
            "Thưởng toàn thành phố từ công trình đặc trưng **thương mại**. Phân khu của công trình quyết định quy tắc.\n• <Chỉ bản đầu tiên> **(mặc định)** = một thưởng toàn thành phố cho mỗi loại công trình đặc trưng.\n• <Không có thưởng toàn thành phố> = không có thưởng từ công trình đặc trưng thương mại.\n• <Cộng dồn mặc định> = mỗi bản sao đã đặt cộng thưởng của nó.\nLưu ý: <chữ thưởng màu xanh> vẫn hiện dù tắt thưởng vì là một phần mô tả công trình.", // 69
            "Công nghiệp toàn thành phố", // 70
            "Thưởng toàn thành phố từ công trình đặc trưng **công nghiệp**. Văn phòng có quy tắc riêng bên dưới.\n• <Chỉ bản đầu tiên> **(mặc định)** = một thưởng toàn thành phố cho mỗi loại công trình đặc trưng.\n• <Không có thưởng toàn thành phố> = không có thưởng từ công trình đặc trưng công nghiệp.\n• <Cộng dồn mặc định> = mỗi bản sao đã đặt cộng thưởng của nó.\nLưu ý: <chữ thưởng màu xanh> vẫn hiện dù tắt thưởng vì là một phần mô tả công trình.", // 71
            "Văn phòng toàn thành phố", // 72
            "Thưởng toàn thành phố từ công trình đặc trưng **văn phòng**. Phân khu của công trình quyết định quy tắc.\n• <Chỉ bản đầu tiên> **(mặc định)** = một thưởng toàn thành phố cho mỗi loại công trình đặc trưng.\n• <Không có thưởng toàn thành phố> = không có thưởng từ công trình đặc trưng văn phòng.\n• <Cộng dồn mặc định> = mỗi bản sao đã đặt cộng thưởng của nó.\nLưu ý: <chữ thưởng màu xanh> vẫn hiện dù tắt thưởng vì là một phần mô tả công trình.", // 73
            "Độc đáo khác toàn thành phố", // 74
            "Thưởng toàn thành phố từ công trình độc đáo **không** phải công trình đặc trưng theo phân khu.\nGồm tòa thị chính, ngân hàng thành phố và công trình hành chính độc đáo.\n• <Chỉ bản đầu tiên> **(mặc định)** = một thưởng toàn thành phố cho mỗi loại công trình.\n• <Không có thưởng toàn thành phố> = không có thưởng từ các công trình này.\n• <Cộng dồn mặc định> = mỗi bản sao cộng thưởng. Bản sao thêm cần <Cho phép nhiều bản sao>.\nKhông thay đổi dịch vụ thông thường không độc đáo.", // 75
            "Sức hút của thành phố", // 76
            "• <Chỉ bản đầu tiên> = một thưởng sức hút toàn thành phố cho mỗi loại công trình độc đáo hoặc đặc trưng đủ điều kiện.\n• <Cộng dồn mặc định> = mỗi bản sao đóng góp.\n• <Không có thưởng sức hút> = tắt đóng góp của các công trình đủ điều kiện.\n**Hiển thị quy tắc đã chọn, không phải giá trị thưởng.**\nXem chỉ số điều chỉnh thực tế tại **Giới thiệu > Ghi báo cáo trạng thái vào nhật ký**. Mô tả xanh lá không đổi.", // 77
            "Thưởng khu công viên", // 78
            "Thưởng toàn thành phố từ khu công viên (mới trong 1.7). Mod này <không làm giảm chúng>.\nCần chính sách khu công viên cấp thưởng và công trình công viên phù hợp trong khu đó:\n**Tốt nghiệp sở thú** = sở thú (cao đẳng/đại học), **Bảo trì** = công viên giải trí, **Bệnh tật** = khu bảo tồn thiên nhiên, **Chấp nhận thuế** = công viên đô thị, **Niềm tự hào công viên** = loại công viên đã lên cấp.\nGiá trị gốc, kể cả giới hạn của trò chơi.", // 79
            "Kiểm tra thưởng toàn thành phố", // 80
            "Kết quả kiểm tra tự động gần nhất, so sánh thưởng toàn thành phố của trò chơi với kết quả mod.\n**PASS** = chỉ bản sao bị chặn mất thưởng; thưởng khu công viên và phần còn lại khớp với trò chơi.\n**CHECK** = có khác biệt; gửi nhật ký.\nKiểm tra sau khi tải thành phố, đổi thưởng và dùng **Giới thiệu > Ghi báo cáo trạng thái vào nhật ký**. Bỏ tạm dừng trò chơi vài giây.", // 81
            "{0} khu công viên | chưa có thưởng toàn thành phố", // 82
            "{0} khu công viên | Tự hào {1} | Chấp nhận thuế {2} | Tốt nghiệp sở thú {3}/{4} | Bảo trì {5} | Bệnh tật {6}", // 83
            "Chưa kiểm tra – bỏ tạm dừng vài giây", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – xem nhật ký | {0} | {1}", // 86
            "Sức hút và hiệu ứng lân cận", // 87
            "Ẩn mọi thông báo mở khóa đặc trưng", // 88
            "Ẩn mọi thông báo mở khóa công trình đặc trưng (mặc định TẮT):\n- Bao gồm RSB, game gốc, DLC và gói khu vực, ví dụ Iceflake Arena và các công trình trong gói Vương quốc Anh.\n- Hoạt động ngay cả khi không dùng tính năng mở khóa của RSB. Không cần bật tùy chọn ẩn thông báo mở khóa hàng loạt.\n- **Không ảnh hưởng:** thông báo mốc phát triển và lên cấp công viên vẫn hiện nếu được bật trong tùy chọn trò chơi.", // 89

            // Visitor capacity diagnostics
            "Ghi sức chứa khách vào nhật ký", // 90
            "Dùng để gỡ lỗi:\nĐo số chỗ giải trí của công trình đặc trưng và sức chứa mà mod có thể điều chỉnh.\nChỉ đọc, không thay đổi gì. Hãy tải thành phố trước.", // 91
            "Đo sức chứa mỗi giờ", // 92
            "Dùng để gỡ lỗi:\nMỗi giờ trong game ghi một dòng: địa điểm, số chỗ và khách hiện có, chia theo công trình đặc trưng, thường và hỗn hợp.\nDùng để đo dài hạn. Chỉ đọc; tự tắt khi tải lại mod.", // 93
        };

        public LocaleVI(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
