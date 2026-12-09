# TIẾN ĐỘ DỰ ÁN ESCAPE DUNGEON (PROGRESS CHECKLIST)

## Giai đoạn 0: Khảo sát & Thống nhất kế hoạch
- [x] Khảo sát mã nguồn, phiên bản Unity (6000.0.23f1 URP)
- [x] Kiểm chứng 6 vấn đề kỹ thuật & phân tích lỗi quái kẹt tường
- [ ] Duyệt kế hoạch cập nhật (bổ sung AI fix + Kiến thức nền tảng)

---

## Giai đoạn 1: Sửa lỗi build & Dọn sạch code runtime
- [ ] Bước 1.1: Tạo nhánh Git an toàn (`refactor/cv-ready`) & sao lưu dự án
- [ ] Bước 1.2: Dọn dẹp using Editor/test thừa (`DFSSolver.cs`, `PathVisualizer.cs`, `EnemyController.cs`)
- [ ] Bước 1.3: Sửa lỗi guard clause thứ tự null check tại `MazeGenerator.cs`
- [ ] Bước 1.4: Dọn cảnh báo Console & chuẩn hóa naming conventions
- [ ] Bước 1.5: Thử nghiệm Build Standalone Windows & WebGL (kiểm tra runtime build)

---

## Giai đoạn 2: Bản chơi phát hành & Video Showcase
- [ ] Bước 2.1: Đóng gói bản Release Windows (ZIP) và đưa lên itch.io / GitHub Releases
- [ ] Bước 2.2: Kịch bản và quay video gameplay 30–60s chất lượng cao

---

## Giai đoạn 3: Dọn dẹp Repo & Viết README chuẩn chỉnh
- [ ] Bước 3.1: Tối ưu `.gitignore` (chặn file IDE `.idea`, cache rác) & dọn demo assets thừa
- [ ] Bước 3.2: Viết README.md chuyên nghiệp (tiếng Anh) kèm Credits bên thứ ba

---

## Giai đoạn 4: Hiểu sâu code dự án gắn liền Kiến thức nền tảng (OOP, CTDL&GT, Unity Lifecycle)
- [ ] Bước 4.1: Thuật toán sinh mê cung Recursive Backtracking (`MazeGenerator.cs`, `MazeGrid.cs`)
  - *Nền tảng:* Cấu trúc dữ liệu Stack vs Queue, Đệ quy vs Khử đệ quy, Ma trận 2 chiều `[,]`.
- [ ] Bước 4.2: Thuật toán DFS & Tái tạo vết đường đi (`DFSSolver.cs`, `PathVisualizer.cs`)
  - *Nền tảng:* Duyệt đồ thị (Graph Traversal), Độ phức tạp Big-O ($O(V+E)$), Backtracking qua mảng vết `parent[,]`.
- [ ] Bước 4.3: Luồng vòng đời trò chơi & Quản trị trạng thái (`GameManager.cs`)
  - *Nền tảng:* Vòng đời Unity (Awake -> OnEnable -> Start -> Update -> FixedUpdate -> LateUpdate -> OnDestroy).
- [ ] Bước 4.4: Hệ thống Lưu/Tải dữ liệu JSON (`LocalSaveSystem.cs`)
  - *Nền tảng:* Serialization, quản lý bộ nhớ Heap/Stack, `Application.persistentDataPath` trên PC vs WebGL vs Mobile.
- [ ] Bước 4.5: Ôn tập cốt lõi OOP & SOLID qua kiến trúc hiện tại của dự án
  - *Nền tảng:* 4 tính chất OOP (Đóng gói, Kế thừa, Đa hình, Trừu tượng) & 5 nguyên lý SOLID ứng dụng trong game dev.

---

## Giai đoạn 5: Nâng cấp kiến trúc & Sửa triệt để Enemy AI (Hết kẹt tường, rượt mượt mà)
- [ ] Bước 5.1: Phân tích nguyên nhân gốc rễ lỗi kẹt tường của Enemy (Transform translation vs Physics/NavMesh/Grid)
- [ ] Bước 5.2: Tái cấu trúc Enemy AI sang State Machine (FSM: Idle, Patrol, Chase, Attack)
- [ ] Bước 5.3: Cải tiến cơ chế di chuyển/tìm đường cho Enemy (Grid-based pathfinding hoặc Raycast/NavMesh chống kẹt tường)
- [ ] Bước 5.4: Phân rã God Class `GameManager.cs` theo Single Responsibility Principle (SRP)

---

## Giai đoạn 6: Kiểm thử tự động (Unit Test) & Cài đặt BFS/A* đối sánh
- [ ] Bước 6.1: Viết Unit Test cho `MazeGenerator` và `DFSSolver` với Unity Test Framework (NUnit)
- [ ] Bước 6.2: Triển khai thuật toán BFS (tìm đường ngắn nhất), so sánh trực tiếp với DFS về số bước & thời gian
- [ ] Bước 6.3: Dùng Unity Profiler đo đạc FPS, GC Alloc khi sinh mê cung & chạy AI, ghi số liệu thực tế vào README

---

## Giai đoạn 7: Đưa vào CV & Bộ câu hỏi phỏng vấn thực tế
- [ ] Bước 7.1: Soạn 3-4 bullet points chuẩn STAR cho CV (Song ngữ Anh - Việt) nêu bật thuật toán & kiến trúc FSM
- [ ] Bước 7.2: Bộ câu hỏi phỏng vấn kỹ thuật chuyên sâu (OOP, C#, Unity Lifecycle, Thuật toán & cách trả lời trung thực về AI)
