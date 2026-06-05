Console.WriteLine("Bài 1: Hồ sơ lập trình viên căn bản:");
string name = "Dao Ngoc Quang";
int age = 26;
double height = 1.65;
char gender = 'M';
Console.WriteLine($"Họ và tên: {name}, tuổi: {age}, " +
    $"chiều cao: {height}, giới tính {gender}.\n");

Console.WriteLine("Bài 2: Tự động tính tuổi:");
int birthYear = 2000;
int curentYear = 2026;
int currentAge = curentYear - birthYear;
Console.WriteLine("Tuổi hiện tại của bạn là: " + birthYear + ".\n");

Console.WriteLine("Bài 3: Ghép họ và tên chuẩn hóa:");
string ho = "Dao";
string tenDem = "Ngoc";
string ten = "Quang";
Console.WriteLine("Họ và tên của tôi là: " + ho + " " + tenDem + " " + ten + ".\n");

Console.WriteLine("Bài 4: Khai báo thông tin sản phẩm:");
string productName = "Laptop";
string productId = "12345";
int amount = 50;
bool isAvailable = true;
Console.WriteLine($"Tên sản phẩm: {productName}, mã sản phẩm: {productId}, " +
    $"số lượng: {amount}, có sẵn: {isAvailable}.\n");

Console.WriteLine("Bài 5: Chu vi và Diện tích hình vuông:");
int squareSideLength = 5;
int chuViHinhVuong = 4 * squareSideLength;
int dienTichHinhVuong = squareSideLength * squareSideLength;
Console.WriteLine($"Hình vuông có cạnh {squareSideLength}. Chu vi hình vuông: {chuViHinhVuong}, diện tích hình vuông: {dienTichHinhVuong}.\n");

Console.WriteLine("Bài 6: Tính toán trên hình chữ nhật:");
double rectangleLongLength = 10.5;
double rectangleShortLength = 5.2;
double chuViHinhChuNhat = 2 * (rectangleLongLength + rectangleShortLength);
double dienTichHinhChuNhat = rectangleLongLength * rectangleShortLength;
Console.WriteLine($"Hình chữ nhật có chiều dài {rectangleLongLength} và chiều rộng {rectangleShortLength}. Chu vi hình chữ nhật: {chuViHinhChuNhat}, diện tích hình chữ nhật: {dienTichHinhChuNhat}.\n");

Console.WriteLine("Bài 7: Hình tròn và hằng số Const:");
const double PI = 3.14159;
const double radius = 5.5;
double chuViHinhTron = 2 * PI * radius;
double dienTichHinhTron = PI * radius * radius;
Console.WriteLine($"Hình tròn có bán kính {radius}. Chu vi hình tròn: {chuViHinhTron}, diện tích hình tròn: {dienTichHinhTron}.\n");

Console.WriteLine("Bài 8: Tính vận tốc di chuyển (Bẫy ép kiểu số thực):");
int distance = 105;
int time = 2;
float speed = (float)distance / time;
Console.WriteLine($"Quãng đường: {distance} km, thời gian: {time} giờ. Vận tốc di chuyển: {speed} km/h.\n");

Console.WriteLine("Bài 9: Chuyển đổi tiền tệ thông minh:");
double usdAmount = 120.5;
int vndExchangeRate = 25450;
int vndAmount = (int)(usdAmount * vndExchangeRate);
Console.WriteLine($"Số tiền: {usdAmount} USD, tỷ giá: {vndExchangeRate} VND/USD. Số tiền sau khi chuyển đổi: {vndAmount} VND.\n");

Console.WriteLine("Bài 10: Chia kẹo cho học sinh (Toán tử / và %):");
int totalCandies = 32;
int numberOfStudents = 6;
int candiesPerStudent = totalCandies / numberOfStudents;
int remainingCandies = totalCandies % numberOfStudents;
Console.WriteLine($"Tổng số kẹo: {totalCandies}, số học sinh: {numberOfStudents}. Mỗi học sinh nhận được: {candiesPerStudent} kẹo, số kẹo còn lại: {remainingCandies} kẹo.\n");

Console.WriteLine("Bài 11: Phân tách tuần và ngày lẻ:");
int totalDays = 45;
int weeks = totalDays / 7;
int days = totalDays % 7;
Console.WriteLine($"Tổng số ngày: {totalDays}. Số tuần: {weeks}, số ngày lẻ: {days}.\n");

Console.WriteLine("Bài 12: Quy đổi giây sang Giờ-Phút-Giây:");
int totalSeconds = 3665;
int hours = totalSeconds / 3600;
int remainingMinutes = (totalSeconds % 3600) / 60;
int remainingSeconds = totalSeconds % 60;
Console.WriteLine($"Tổng số giây: {totalSeconds}. Quy đổi: {hours} giờ, {remainingMinutes} phút, {remainingSeconds} giây.\n");

Console.WriteLine("Bài 13: Tính điểm tích lũy (Toán tử gán kết hợp):");
int currentPoints = 100;
currentPoints += 50;
currentPoints -= 30;
currentPoints *= 2;
Console.WriteLine($"Điểm tích lũy cuối cùng: {currentPoints}.\n");

Console.WriteLine("Bài 14: Thử thách Tiền tố và Hậu tố (Increment / Decrement):");
int a = 10;
int b = a++;
int c = ++a;
Console.WriteLine($"Giá trị của a: {a}, b: {b}, c: {c}.");
Console.WriteLine("Giải thích: b nhận giá trị của a trước khi tăng (10), sau đó a tăng lên 11. c tăng a từ 11 lên 12 trước, rồi nhận giá trị 12.\n");

Console.WriteLine("Bài 15: Tính lương thực lĩnh khấu trừ bảo hiểm:");
long salary = 12000000;
float heSoLuong = 1.5f;
float insuranceDeduction = 0.105f;
long actualSalary = (long)(salary * heSoLuong * (1 - insuranceDeduction));
Console.WriteLine($"Lương cơ bản: {salary} VND, hệ số lương: {heSoLuong}, tỷ lệ khấu trừ bảo hiểm: {insuranceDeduction * 100}%. Lương thực lĩnh: {actualSalary} VND.\n");

Console.WriteLine("Bài 16: Kiểm tra số chẵn không dùng IF:");
int n = 26;
bool isEven = n % 2 == 0;
Console.WriteLine($"Số {n} là số chẵn: {isEven}.\n");

Console.WriteLine("Bài 17: Kiểm tra kết quả đạt/trượt:");
double score = 4.8;
bool isPassed = score >= 5.0;
Console.WriteLine($"Điểm số: {score}. Kết quả đạt: {isPassed}.\n");

Console.WriteLine("Bài 18: Kiểm tra số nằm trong khoảng (Toán tử AND):");
int x = 35;
bool isInRange = x >= 10 && x <= 50;
Console.WriteLine($"Số {x} nằm trong khoảng từ 10 đến 50: {isInRange}.\n");

Console.WriteLine("Bài 19: Điều kiện kích hoạt chuyến đi (Toán tử Logic kết hợp):");
bool isRaining = false;
bool hasMoney = true;
bool canGoOut = !isRaining && hasMoney;
Console.WriteLine($"Trời mưa: {isRaining}, có tiền: {hasMoney}. Có thể đi dã ngoại: {canGoOut}.\n");

Console.WriteLine("Bài 20: Ứng dụng tính BMI và cảnh báo thừa cân:");
float weight = 78.5f;
float heightInMeters = 1.75f;
float bmi = weight / (heightInMeters * heightInMeters);
bool isOverweight = bmi >= 25.0f;
Console.WriteLine($"Cân nặng: {weight} kg, chiều cao: {heightInMeters} m. BMI: {bmi}. Cảnh báo thừa cân: {isOverweight}.\n");