create database PRN212_ProjectWebOnThiBangLaiXeMay_Database

use PRN212_ProjectWebOnThiBangLaiXeMay_Database

-- Tạo bảng Users
CREATE TABLE Users (
    user_id INT IDENTITY(1,1) PRIMARY KEY,
	full_name NVARCHAR(MAX) NOT NULL,
    username NVARCHAR(100) NOT NULL UNIQUE,
    password NVARCHAR(100) NOT NULL, 
	confirmpassword NVARCHAR(100) NOT NULL,
	email NVARCHAR(100) NOT NULL UNIQUE,
	date_of_birth Date NOT NULL,
	gender NVARCHAR(MAX) CHECK (gender IN ('Male', 'Female')),
    created_at DATETIME DEFAULT GETDATE(),
    role NVARCHAR(20) DEFAULT 'User' CHECK (role IN ('User', 'Admin'))
);
GO

Insert into Users (full_name, username, password, confirmpassword, email, date_of_birth, gender, role)
values 
		(N'User 1', N'user1', N'Password1', N'Password1', N'user1@example.com', '01/01/2001', 'Male', 'User'),
		(N'User 2', N'user2', N'Password2', N'Password2', N'user2@example.com', '02/02/2002', 'Female', 'User'),
		(N'Admin 123', N'admin123', N'Password123', N'Password123', N'admin123@example.com', '03/03/2003', 'Male', 'Admin'),
		(N'Admin 456', N'admin456', N'Password456', N'Password456', N'admin456@example.com', '04/04/2004', 'Female', 'Admin');

		SELECT * FROM Users
-- Tạo bảng Exams
CREATE TABLE Exams (
    exam_id INT IDENTITY(1,1) PRIMARY KEY,
    exam_title NVARCHAR(100) NOT NULL,
    description NVARCHAR(MAX),
    created_at DATETIME DEFAULT GETDATE()
);
GO
INSERT INTO Exams (exam_title, description) VALUES
(N'Đề Ôn Thi Số 1', N'Đề thi số 1 cho ôn thi bằng lái xe máy'),
(N'Đề Ôn Thi Số 2', N'Đề thi số 2 cho ôn thi bằng lái xe máy');
GO


-- Tạo bảng Questions
create TABLE Questions (
    question_id INT IDENTITY(1,1) PRIMARY KEY,
    exam_id INT,
	question_no Int,
    question_text NVARCHAR(MAX) NOT NULL,    
    answer_option1 NVARCHAR(MAX) NOT NULL,
    answer_option2 NVARCHAR(MAX) NOT NULL,
    answer_option3 NVARCHAR(MAX),
    answer_option4 NVARCHAR(MAX),
	correct_answer NVARCHAR(MAX) NOT NULL,
	imgUrl NVARCHAR(MAX),
    FOREIGN KEY (exam_id) REFERENCES Exams(exam_id)
);
GO
-- Chèn dữ liệu vào bảng Questions
INSERT INTO Questions (exam_id, question_no, question_text, correct_answer, answer_option1, answer_option2, answer_option3, answer_option4, imgUrl)
VALUES 
(1, 1, N'Bạn đang lái xe phía trước có một xe cứu thương đang phát tín hiệu ưu tiên bạn có được phép vượt hay không?', N'Không được vượt.', N'Không được vượt.', N'Được vượt khi đang đi trên cầu.', N'Được phép vượt khi đi qua nơi giao nhau có ít phương tiện cùng tham gia giao thông.', N'Được vượt khi đảm bảo an toàn.', NULL),
(1, 2, N'Dải phân cách trên đường bộ gồm những loại nào?', N'Dải phân cách gồm loại cố định và loại di động.', N'Dải phân cách gồm loại cố định và loại di động.', N'Dải phân cách gồm tường chống ồn, hộ lan cứng và hộ lan mềm.', N'Dải phân cách gồm giá long môn và biển báo hiệu đường bộ.', NULL, NULL),
(1, 3, N'Khi điều khiển xe trên đường vòng người lái xe cần phải làm gì để đảm bảo an toàn?', N'Quan sát cẩn thận các chướng ngại vật và báo hiệu bằng còi, đèn; giảm tốc độ tới mức cần thiết, về số thấp và thực hiện quay vòng với tốc độ phù hợp với bán kính cong của đường vòng.', N'Quan sát cẩn thận các chướng ngại vật và báo hiệu bằng còi, đèn; giảm tốc độ tới mức cần thiết, về số thấp và thực hiện quay vòng với tốc độ phù hợp với bán kính cong của đường vòng.', N'Quan sát cẩn thận các chướng ngại vật và báo hiệu bằng còi, đèn; tăng tốc để nhanh chóng qua đường vòng, đạp ly hợp (côn) và giảm tốc độ sau khi qua đường vòng.', NULL, NULL, NULL),
(1, 4, N'Khái niệm phương tiện giao thông thô sơ đường bộ được hiểu thế nào là đúng?', N'Gồm xe đạp (kể cả xe đạp máy, xe đạp điện), xe xích lô, xe lăn dùng cho người khuyết tật, xe súc vật kéo và các loại xe tương tự.', N'Gồm xe đạp (kể cả xe đạp máy, xe đạp điện), xe xích lô, xe lăn dùng cho người khuyết tật, xe súc vật kéo và các loại xe tương tự.', N'Gồm xe đạp (kể cả xe đạp máy, xe đạp điện), xe gắn máy, xe cơ giới dùng cho người khuyết tật và xe máy chuyên dùng.', N'Gồm xe ô tô, máy kéo, rơ moóc hoặc sơ mi rơ moóc được kéo bởi xe ô tô, máy kéo.', NULL, NULL),
(1, 5, N'Bạn đang lái xe phía trước có một xe cảnh sát giao thông không phát tín hiệu ưu tiên bạn có được phép vượt hay không?', N'Được vượt khi đảm bảo an toàn.', N'Không được vượt.', N'Được vượt khi đang đi trên cầu.', N'Được phép vượt khi đi qua nơi giao nhau có ít phương tiện cùng tham gia giao thông.', N'Được vượt khi đảm bảo an toàn.', NULL),
(1, 6, N'Khái niệm về văn hóa giao thông được hiểu như thế nào là đúng?', N'Cả ý 1 và ý 2.', N'Là sự hiểu biết và chấp hành nghiêm chỉnh pháp luật về giao thông; là ý thức trách nhiệm với cộng đồng khi tham gia giao thông.', N'Là ứng xử có văn hóa, có tình yêu thương con người trong các tình huống không may xảy ra khi tham gia giao thông.', N'Cả ý 1 và ý 2.', NULL, NULL),
(1, 7, N'Khái niệm người điều khiển giao thông được hiểu như thế nào là đúng?', N'Là cảnh sát giao thông, người được giao nhiệm vụ hướng dẫn giao thông tại nơi thi công, nơi ùn tắc giao thông, ở bến phà, tại cầu đường bộ đi chung với đường sắt.', N'Là người điều khiển phương tiện tham gia giao thông tại nơi thi công, nơi ùn tắc giao thông, ở bến phà, tại cầu đường bộ đi chung với đường sắt.', N'Là cảnh sát giao thông, người được giao nhiệm vụ hướng dẫn giao thông tại nơi thi công, nơi ùn tắc giao thông, ở bến phà, tại cầu đường bộ đi chung với đường sắt.', N'Là người tham gia giao thông tại nơi thi công, nơi ùn tắc giao thông, ở bến phà, tại cầu đường bộ đi chung với đường sắt.', NULL, NULL),
(1, 8, N'Tác dụng của mũ bảo hiểm đối với người ngồi trên xe mô tô hai bánh trong trường hợp xảy ra tai nạn giao thông là gì?', N'Để giảm thiểu chấn thương vùng đầu.', N'Để làm đẹp.', N'Để tránh mưa nắng.', N'Để giảm thiểu chấn thương vùng đầu.', N'Để các loại phương tiện khác dễ quan sát.', NULL),
(1, 9, N'Biển báo hiệu có dạng tam giác đều, viền đỏ, viền màu vàng, trên có hình vẽ màu đen là loại biển gì dưới đây?', N'Biển báo nguy hiểm.', N'Biển báo nguy hiểm.', N'Biển báo cấm.', N'Biển báo hiệu lệnh.', N'Biển báo chỉ dẫn.', NULL),
(1, 10, N'Phương tiện tham gia giao thông đường bộ gồm những loại nào?', N'Cả ý 1 và ý 2.', N'Phương tiện giao thông cơ giới đường bộ.', N'Phương tiện giao thông thô sơ đường bộ và xe máy chuyên dùng.', N'Cả ý 1 và ý 2.', NULL, NULL),
(1, 11, N'Người lái xe phải giảm tốc độ thấp hơn tốc độ tối đa cho phép đến mức cần thiết, chú ý quan sát và chuẩn bị sẵn sàng những tình huống có thể xảy ra để phòng ngừa tai nạn trong các trường hợp nào dưới đây?', N'Gặp biển báo nguy hiểm trên đường.', N'Gặp biển báo nguy hiểm trên đường.', N'Gặp biển chỉ dẫn trên đường.', N'Gặp biển báo hết mọi lệnh cấm.', N'Gặp biển báo hết hạn chế tốc độ tối đa cho phép.', NULL),
(1, 12, N'Tay ga trên xe mô tô hai bánh có tác dụng gì trong các trường hợp dưới đây?', N'Cả ý 1 và ý 2.', N'Để điều khiển xe chạy về phía trước.', N'Để điều tiết công suất động cơ qua đó điều khiển tốc độ của xe.', N'Để điều khiển xe chạy lùi.', N'Cả ý 1 và ý 2.', NULL),
(1, 13, N'Theo Luật Giao thông đường bộ, tín hiệu đèn giao thông gồm 3 màu nào dưới đây?', N'Đỏ - Vàng - Xanh.', N'Đỏ - Vàng - Xanh.', N'Cam - Vàng - Xanh.', N'Vàng - Xanh dương - Xanh lá.', N'Đỏ - Cam - Xanh.', NULL),
(1, 14, N'Các xe đi theo hướng mũi tên, xe nào vi phạm quy tắc giao thông?', N'Xe tải, xe khách, xe mô tô.', N'Xe con, xe tải, xe khách.', N'Xe tải, xe khách, xe mô tô.', N'Xe khách, xe mô tô, xe con.', N'Cả bốn xe.', N'https://cdn.doctailieu.com/images/2020/10/29/2020-09-01-095809.jpg'),
(1, 15, N'Biển nào báo hiệu “Đường hai chiều”?', N'Biển 2.', N'Biển 1.', N'Biển 2.', N'Biển 3.', NULL, N'https://cdn-i.vtcnews.vn/resize/th/upload/2023/09/27/duong-hai-chieu-21132742.png'),
(1, 16, N'Xe nào vi phạm quy tắc giao thông?', N'Xe con.', N'Xe khách.', N'Mô tô.', N'Xe con.', N'Xe con và mô tô.', N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200903/images/2020-09-03_094334.jpg'),
(1, 17, N'Biển nào báo hiệu “Đường bị thu hẹp”?', N'Biển 1 và 2.', N'Biển 1 và 2.', N'Biển 1 và 3.', N'Biển 2 và 3.', N'Cả ba biển.', N'https://cdn-i.vtcnews.vn/resize/th/upload/2023/12/28/duong-bi-thu-hep-18591710.png'),
(1, 18, N'Khi gặp biển nào thì xe mô tô hai bánh được đi vào?', N'Biển 2 và 3.', N'Không biển nào.', N'Biển 1 và 2.', N'Biển 2 và 3.', N'Cả 3 biển.', N'https://cdn.doctailieu.com/images/2020/11/02/de-a2-12-hinh-2.jpg'),
(1, 19, N'Biển nào chỉ đường dành cho người đi bộ, các loại xe không được đi vào khi gặp biển này?', N'Biển 3.', N'Biển 1.', N'Biển 1 và 3.', N'Biển 3.', N'Cả ba biển.', N'https://cdn.doctailieu.com/images/2020/10/30/de-8-anh-16.jpg'),
(1, 20, N'Biển nào báo hiệu “Đường đôi”?', N'Biển 3.', N'Biển 1.', N'Biển 2.', N'Biển 3.', NULL, N'https://lawnet.vn/ngan-hang-phap-luat/Images/TracNghiemXeB1B2/Cau205.png'),
(1, 21, N'Biển nào (đặt trước ngã ba, ngã tư) cho phép xe được rẽ sang hướng khác?', N'Không biển nào.', N'Biển 1.', N'Biển 2.', N'Không biển nào.', NULL, N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200903/images/2020-09-03_090427.jpg'),
(1, 22, N'Thứ tự các xe đi như thế nào là đúng quy tắc giao thông?', N'Mô tô, xe con, xe tải.', N'Xe tải, xe con, mô tô.', N'Xe con, xe tải, mô tô.', N'Mô tô, xe con, xe tải.', N'Xe con, mô tô, xe tải.', N'https://chungcuhatecolaroma.net.vn/wp-content/uploads/2021/07/thu-tu-cac-xe-di-nhu-the-nao-la-dung-quy-tac-giao-thong.jpg'),
(1, 23, N'Các xe đi theo hướng mũi tên, xe nào vi phạm quy tắc giao thông?', N'Xe khách, xe tải, mô tô.', N'Xe khách, xe tải, mô tô.', N'Xe tải, xe con, mô tô.', N'Xe khách, xe con, mô tô.', NULL, N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200901/images/2020-09-01_105419.jpg'),
(1, 24, N'Chiều dài đoạn đường 500 m từ nơi đặt biển này, người lái xe có được phép bấm còi không?', N'Không được phép.', N'Được phép.', N'Không được phép.', NULL, NULL, N'https://cdn.doctailieu.com/images/2020/10/30/de-7-anh-4.jpg'),
(1, 25, N'Gặp biển báo này, người tham gia giao thông phải xử lý như thế nào?', N'Phải giảm tốc độ đến mức an toàn và không được vượt khi đi qua khu vực này.', N'Dừng xe tại khu vực có trạm Cảnh sát giao thông.', N'Tiếp tục lưu thông với tốc độ bình thường.', N'Phải giảm tốc độ đến mức an toàn và không được vượt khi đi qua khu vực này.', NULL, N'https://cdn-i.vtcnews.vn/resize/th/upload/2023/11/20/tram-canh-sat-giao-thong-10263598.jpg');
GO

INSERT INTO Questions (exam_id, question_no, question_text, correct_answer, answer_option1, answer_option2, answer_option3, answer_option4, imgUrl) 
VALUES 
(2, 1, N'Tại nơi có biển báo hiệu cố định lại có báo hiệu tạm thời thì người tham gia giao thông phải chấp hành hiệu lệnh của báo hiệu nào?', N'Báo hiệu tạm thời.', N'Biển báo hiệu cố định.', N'Báo hiệu tạm thời.', NULL, NULL, NULL),
(2, 2, N'Khái niệm “phương tiện giao thông cơ giới đường bộ” được hiểu thế nào là đúng?', N'Gồm xe ô tô; máy kéo; rơ moóc hoặc sơ mi rơ moóc được kéo bởi xe ô tô, máy kéo; xe mô tô hai bánh; xe mô tô ba bánh, xe gắn máy (kể cả xe máy điện) và các loại xe tương tự.', N'Gồm xe ô tô; máy kéo; xe mô tô hai bánh; xe mô tô ba bánh; xe gắn máy; xe cơ giới dùng cho người khuyết tật và xe máy chuyên dùng.', N'Gồm xe ô tô; máy kéo; rơ moóc hoặc sơ mi rơ moóc được kéo bởi xe ô tô, máy kéo; xe mô tô hai bánh; xe mô tô ba bánh, xe gắn máy (kể cả xe máy điện) và các loại xe tương tự.', NULL, NULL, NULL),
(2, 3, N'Người đủ 16 tuổi được điều khiển các loại xe nào dưới đây?', N'Xe gắn máy có dung tích xi-lanh dưới 50 cm3.', N'Xe mô tô 2 bánh có dung tích xi-lanh từ 50 cm3 trở lên.', N'Xe gắn máy có dung tích xi-lanh dưới 50 cm3.', N'Xe ô tô tải dưới 3,5 tấn; xe chở người đến 9 chỗ ngồi.', N'Tất cả các ý nêu trên.', NULL),
(2, 4, N'Tại nơi đường bộ giao nhau cùng mức với đường sắt chỉ có đèn tín hiệu hoặc chuông báo hiệu, khi đèn tín hiệu màu đỏ đã bật sáng hoặc có tiếng chuông báo hiệu, người tham gia giao thông phải dừng lại ngay và giữ khoảng cách tối thiểu bao nhiêu mét tính từ ray gần nhất?', N'5 mét.', N'5 mét.', N'3 mét.', N'4 mét.', NULL, NULL),
(2, 5, N'Cuộc đua xe chỉ được thực hiện khi nào?', N'Được cơ quan có thẩm quyền cấp phép.', N'Diễn ra trên đường phố không có người qua lại.', N'Được người dân ủng hộ.', N'Được cơ quan có thẩm quyền cấp phép.', NULL, NULL),
(2, 6, N'Khi điều khiển xe mô tô quay đầu người lái xe cần thực hiện như thế nào để đảm bảo an toàn?', N'Tất cả các ý nêu trên.', N'Bật tín hiệu báo rẽ trước khi quay đầu, từ từ giảm tốc độ đến mức có thể dừng lại.', N'Chỉ quay đầu xe tại những nơi được phép quay đầu.', N'Quan sát an toàn các phương tiện tới từ phía trước, phía sau, hai bên đồng thời nhường đường cho xe từ bên phải và phía trước đi tới.', N'Tất cả các ý nêu trên.', NULL),
(2, 7, N'Kỹ thuật cơ bản để giữ thăng bằng khi điều khiển xe mô tô đi trên đường gồ ghề như thế nào trong các trường hợp dưới đây?', N'Đứng thẳng trên giá gác chân lái sau đó hơi gập đầu gối và khuỷu tay, đi chậm để không nẩy quá mạnh.', N'Đứng thẳng trên giá gác chân lái sau đó hơi gập đầu gối và khuỷu tay, đi chậm để không nẩy quá mạnh.', N'Ngồi lùi lại phía sau, tăng ga vượt nhanh qua đoạn đường xóc.', N'Ngồi lệch sang bên trái hoặc bên phải để lấy thăng bằng qua đoạn đường gồ ghề.', NULL, NULL),
(2, 8, N'Biển báo hiệu hình tròn có nền xanh lam có hình vẽ màu trắng là loại biển gì dưới đây?', N'Biển báo hiệu lệnh phải thi hành.', N'Biển báo nguy hiểm.', N'Biển báo cấm.', N'Biển báo hiệu lệnh phải thi hành.', N'Biển báo chỉ dẫn.', N'https://cdn.doctailieu.com/images/2020/10/29/bien-bao-hieu-nen-xanh.jpg'),
(2, 9, N'Trên đường đang xảy ra ùn tắc những hành vi nào sau đây là thiếu văn hóa khi tham gia giao thông?', N'Tất cả các ý nêu trên.', N'Bấm còi liên tục thúc giục các phương tiện phía trước nhường đường.', N'Đi lên vỉa hè, tận dụng mọi khoảng trống để nhanh chóng thoát khỏi nơi ùn tắc.', N'Lấn sang trái đường cố gắng vượt lên xe khác.', N'Tất cả các ý nêu trên.', NULL),
(2, 10, N'Làn đường là gì?', N'Là một phần của phần đường xe chạy được chia theo chiều dọc của đường, có bề rộng đủ cho xe chạy an toàn.', N'Là một phần của phần đường xe chạy được chia theo chiều dọc của đường, sử dụng cho xe chạy.', N'Là một phần của phần đường xe chạy được chia theo chiều dọc của đường, có bề rộng đủ cho xe chạy an toàn.', N'Là đường cho xe ô tô chạy, dừng, đỗ an toàn.', NULL, NULL),
(2, 11, N'Trên đường bộ (trừ đường cao tốc) trong khu vực đông dân cư, đường đôi có dải phân cách giữa, xe mô tô hai bánh, ô tô chở người đến 30 chỗ tham gia giao thông với tốc độ tối đa cho phép là bao nhiêu?', N'60 km/h.', N'60 km/h.', N'50 km/h.', N'40 km/h.', NULL, NULL),
(2, 12, N'Người điều khiển xe mô tô phải giảm tốc độ và hết sức thận trọng khi qua những đoạn đường nào dưới đây?', N'Tất cả các ý nêu trên.', N'Đường ướt, đường có sỏi cát trên nền đường.', N'Đường hẹp có nhiều điểm giao cắt từ hai phía.', N'Đường đèo dốc, vòng liên tục.', N'Tất cả các ý nêu trên.', NULL),
(2, 13, N'Trên đường một chiều có vạch kẻ phân làn đường, xe thô sơ và xe cơ giới phải đi như thế nào là đúng quy tắc giao thông?', N'Xe thô sơ phải đi trên làn đường bên phải trong cùng; xe cơ giới, xe máy chuyên dùng đi trên làn đường bên trái.', N'Xe thô sơ phải đi trên làn đường bên trái trong cùng, xe cơ giới, xe máy chuyên dùng đi trên làn đường bên phải.', N'Xe thô sơ phải đi trên làn đường bên phải trong cùng; xe cơ giới, xe máy chuyên dùng đi trên làn đường bên trái.', N'Xe thô sơ đi trên làn đường phù hợp không gây cản trở giao thông, xe cơ giới, xe máy chuyên dùng đi trên làn đường bên phải.', NULL, NULL),
(2, 14, N'Biển nào dưới đây các phương tiện không được phép đi vào?', N'Biển 1 và 2.', N'Biển 1.', N'Biển 2.', N'Biển 1 và 2.', NULL, N'https://cdn.doctailieu.com/images/2020/11/02/de-a2-13-hinh-3.jpg'),
(2, 15, N'Vạch dưới đây có ý nghĩa gì?', N'Vị trí dừng xe của các phương tiện vận tải hành khách công cộng.', N'Vị trí dừng xe của các phương tiện vận tải hành khách công cộng.', N'Báo cho người điều khiển được dừng phương tiện trong phạm vi phần mặt đường có bố trí vạch để tránh ùn tắc giao thông.', N'Dùng để xác định vị trí giữa các phương tiện trên đường.', NULL, N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200901/images/2020-09-01_163529.jpg'),
(2, 16, N'Biển nào báo hiệu bắt đầu đoạn đường vào phạm vi khu dân cư, các phương tiện tham gia giao thông phải tuân theo các quy định đi đường được áp dụng ở khu đông dân cư?', N'Biển 1.', N'Biển 1.', N'Biển 2.', NULL, NULL, N'https://cdn.doctailieu.com/images/2020/10/30/de-2-anh-2.jpg'),
(2, 17, N'Biển nào xe được phép quay đầu nhưng không được rẽ trái?', N'Biển 1.', N'Biển 1.', N'Biển 2.', N'Cả hai biển.', NULL, N'https://cdn-i.vtcnews.vn/upload/2023/11/15/duoc-phep-quay-dau-20370940.png'),
(2, 18, N'Trong hình dưới đây, xe nào chấp hành đúng quy tắc giao thông?', N'Tất cả các loại xe trên.', N'Chỉ xe khách, mô tô.', N'Tất cả các loại xe trên.', N'Không xe nào chấp hành đúng quy tắc giao thông.', NULL, N'https://cdn.doctailieu.com/images/2020/10/30/de-8-anh-12.jpg'),
(2, 19, N'Biển nào cấm các phương tiện giao thông đường bộ rẽ trái?', N'Biển 1 và 2.', N'Biển 1 và 2.', N'Biển 1 và 3.', N'Biển 2 và 3.', N'Cả ba biển.', N'https://cdn.doctailieu.com/images/2020/10/30/de-thi-a2-de-5-hinh-2.jpg'),
(2, 20, N'Theo tín hiệu đèn của xe cơ giới, xe nào vi phạm quy tắc giao thông?', N'Cả 2 xe.', N'Xe mô tô.', N'Xe ô tô con.', N'Không xe nào vi phạm.', N'Cả 2 xe.', N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200904/images/2020-09-04_092736.jpg'),
(2, 21, N'Biển nào xe mô tô hai bánh được đi vào?', N'Biển 2 và 3.', N'Biển 1 và 2.', N'Biển 1 và 3.', N'Biển 2 và 3.', NULL, N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200911/images/2020-09-11_101204.jpg'),
(2, 22, N'Trong hình dưới, những xe nào vi phạm quy tắc giao thông?', N'Xe con (E), mô tô (C).', N'Xe con (E), mô tô (C).', N'Xe tải (A), mô tô (D).', N'Xe khách (B), mô tô (C).', N'Xe khách (B), mô tô (D).', N'https://s.tracnghiem.net/images/fckeditor/upload/2020/20200901/images/2020-09-01_105607.jpg'),
(2, 23, N'Biển nào báo hiệu “Giao nhau với đường không ưu tiên”?', N'Biển 1.', N'Biển 1.', N'Biển 2.', N'Biển 3.', N'Biển 2 và 3.', N'https://th.bing.com/th/id/R.c8f039667ccee2ea801613712fc5ce63?rik=dbtmRgY37L3EPQ&pid=ImgRaw&r=0'),
(2, 24, N'Gặp biển nào người tham gia giao thông phải đi chậm và thận trọng đề phòng khả năng xuất hiện và di chuyển bất ngờ của trẻ em trên mặt đường?', N'Biển 2.', N'Biển 1.', N'Biển 2.', NULL, NULL, N'https://cdn.doctailieu.com/images/2020/10/30/de-8-anh-7.jpg'),
(2, 25, N'Biển nào báo hiệu “Giao nhau với đường sắt có rào chắn”?', N'Biển 1.', N'Biển 1.', N'Biển 2 và 3.', N'Biển 3.', NULL, N'https://api.toploigiai.vn/storage/uploads/bien-nao-bao-hieu-giao-nhau-voi-duong-sat-co-rao-chan_1');
select * from Questions
-- Tạo bảng ExamResults
create TABLE ExamResults (
    result_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT,
    exam_id INT,   
    correct_answers INT,
    exam_date DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (user_id) REFERENCES Users(user_id),
    FOREIGN KEY (exam_id) REFERENCES Exams(exam_id)
);
GO
-- Tạo bảng ExamResultDetail
create TABLE ExamResultDetail (
    result_detail_id INT IDENTITY(1,1) PRIMARY KEY,
    result_id INT,
    question_id INT,
    selected_answer NVARCHAR(MAX),
    FOREIGN KEY (result_id) REFERENCES ExamResults(result_id),
    FOREIGN KEY (question_id) REFERENCES Questions(question_id)
);
GO

select * from ExamResultDetail
ALTER DATABASE PRN212_ProjectWebOnThiBangLaiXeMay_Database SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE PRN212_ProjectWebOnThiBangLaiXeMay_Database;