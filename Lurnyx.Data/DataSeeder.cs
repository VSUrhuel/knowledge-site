using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Data {
  /// <summary>
  /// A static class to provide initial data for the database.
  /// </summary>
  public static class DataSeeder
  {
    public static void Seed(ModelBuilder modelBuilder)
    {
      var now = DateTime.UtcNow;
      int workFactor = 12;

      #region  1. Seed Users
      var users = new List<User> {
          new User {
              Id = 1,
              FirstName = "Admin",
              LastName = "Account",
              Email = "admin.account@lurnyx.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.ADMIN,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 2,
              FirstName = "SuperAdmin",
              LastName = "Account",
              Email = "super.admin@lurny.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.SUPER_ADMIN,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 3,
              FirstName = "Michael",
              LastName = "Thompson",
              Email = "michael.t@outlook.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 4,
              FirstName = "Sarah",
              LastName = "Martinez",
              Email = "sarah_martinez@gmail.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 5,
              FirstName = "David",
              LastName = "Lee",
              Email = "davidlee88@yahoo.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 6,
              FirstName = "Jessica",
              LastName = "Harris",
              Email = "jessharris@outlook.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 7,
              FirstName = "Daniel",
              LastName = "Nelson",
              Email = "dan.nelson@gmail.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 8,
              FirstName = "Olivia",
              LastName = "Carter",
              Email = "olivia.carterwork@yahoo.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 9,
              FirstName = "Robert",
              LastName = "Baker",
              Email = "robertbaker@outlook.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 10,
              FirstName = "Sophia",
              LastName = "Green",
              Email = "sophia.green2023@gmail.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 11,
              FirstName = "William",
              LastName = "Adams",
              Email = "will.adams@yahoo.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 12,
              FirstName = "Ava",
              LastName = "Hall",
              Email = "ava.hall5@outlook.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 13,
              FirstName = "Christopher",
              LastName = "Young",
              Email = "cyoung@gmail.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 14,
              FirstName = "Mia",
              LastName = "Allen",
              Email = "mia_allen@yahoo.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 15,
              FirstName = "Matthew",
              LastName = "King",
              Email = "matthewking@outlook.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 16,
              FirstName = "Charlotte",
              LastName = "Scott",
              Email = "charlotte.scott@gmail.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 17,
              FirstName = "Andrew",
              LastName = "Wright",
              Email = "andrew_wright@yahoo.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 18,
              FirstName = "Amelia",
              LastName = "Torres",
              Email = "amtorres@outlook.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 19,
              FirstName = "Ethan",
              LastName = "Nguyen",
              Email = "ethan.nguyen@gmail.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          },
          new User {
              Id = 20,
              FirstName = "Harper",
              LastName = "Evans",
              Email = "harper.evans99@yahoo.com",
              Password = BCrypt.Net.BCrypt.HashPassword("defaultpass", workFactor),
              ProfileImageUrl = null,
              Role = UserRole.USER,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 1,
              UpdatedBy = 1
          }
      };
      modelBuilder.Entity<User>().HasData(users);
      #endregion

      #region 2. Seed Training Categories 
      var categories = new List<TrainingCategory> {
          new TrainingCategory {
              Id = 1,
              Name = "Programming",
              Description = "Master the fundamentals of programming through this comprehensive beginner's course. Learn essential concepts like variables, loops, conditionals, and functions while working with practical examples. Perfect for absolute beginners, this training establishes a solid foundation for all future coding endeavors.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/55b96c18-6574-41db-b0f4-c2206f814f64.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 2,
              Name = "Website Development",
              Description = "Explore the core technologies of modern web development, including front-end frameworks, back-end architectures, and database integration. Build responsive, scalable web applications from the ground up.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/22bc8ebef610eb881071e1a7007a7a80.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 3,
              Name = "Cybersecurity",
              Description = "Dive into the principles of securing digital systems, networks, and data. Learn about encryption, threat detection, ethical hacking, and best practices for protecting against cyber threats.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/cyber-security-firewall-interface-protection-concept-businesswoman-protecting-herself-from.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 4,
              Name = "Data Structures & Algorithms",
              Description = "Understand the building blocks of efficient software development. Master arrays, linked lists, trees, sorting, and searching algorithms to optimize performance in your applications.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/c7fc020567f7bd15c1ac7dda928dda52.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 5,
              Name = "Database Systems",
              Description = "Learn to design, implement, and manage relational and NoSQL databases. Explore SQL queries, indexing, transactions, and data modeling for real-world applications.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/document-management-system-or-dms-setup-by-it-consultant-with-modern-computer-are-searching.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 6,
              Name = "Cloud Computing",
              Description = "Discover cloud platforms like AWS, Azure, and Google Cloud. Learn to deploy, scale, and manage applications in the cloud while exploring serverless architectures and DevOps practices.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/360_F_889307264_4Uc7TdNpOOg7kOdd0wpguhtpO5qnida0.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 7,
              Name = "Machine Learning & AI",
              Description = "Introduction to artificial intelligence and machine learning concepts. Explore neural networks, data preprocessing, model training, and real-world AI applications.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/ai-machine-learning-hands-of-robot-and-human-touching-on-big-data-network-connection.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 8,
              Name = "Software Engineering Practices",
              Description = "Master industry-standard methodologies like Agile, Scrum, and CI/CD. Learn version control (Git), testing frameworks, and software design patterns for scalable development.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/software-engineering-practices-2.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 9,
              Name = "Networking & Systems",
              Description = "Grasp the fundamentals of computer networks, protocols (TCP/IP), and system administration. Configure routers, troubleshoot connectivity, and understand cloud networking.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/depositphotos_24812691-stock-photo-network-cables-in-a-data.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 10,
              Name = "Embedded Systems & IoT",
              Description = "Explore the intersection of hardware and software in embedded systems. Learn microcontroller programming, sensor integration, and IoT device communication for smart applications.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/embedded-systems-engineering-1800x500-hero.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 11,
              Name = "Game Development",
              Description = "Build interactive games using Unity with C# scripting. Cover game physics, 3D modeling integration, multiplayer networking, and performance optimization for PC/mobile platforms.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/360_F_919837931_ArVwtxgniexGWbCO35L4xg1eNw1r1i8K.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 12,
              Name = "Quantum Computing Basics",
              Description = "Explore the future of computing with quantum algorithms. Learn Q#, quantum gates, and hybrid quantum-classical programming using Microsoft's Quantum Development Kit.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/image.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 13,
              Name = "Blockchain Development",
              Description = "Develop smart contracts and decentralized apps (DApps) with C# and .NET tools like Nethermind. Understand Ethereum, Solidity integration, and blockchain security principles.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/3d-rendering-blockchain-technology_23-2151480176.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 14,
              Name = "AR/VR Development",
              Description = "Create immersive augmented/virtual reality experiences with C# in Unity or Unreal Engine. Master 3D interaction, spatial mapping, and cross-platform deployment for headsets like HoloLens and Oculus.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/amazed-man-interacting-with-virtual-reality_251859-3802.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new TrainingCategory {
              Id = 15,
              Name = "Mobile Development",
              Description = "Master cross-platform mobile app development using C# and .NET technologies like Xamarin and .NET MAUI. Learn to build, test, and deploy iOS and Android apps with shared codebases, integrating REST APIs, SQLite databases, and cloud services. Explore UI/UX design principles, performance optimization, and platform-specific features to create scalable, production-ready applications.",
              CoverImageUrl = "https://qjdzumwjsejtsekslrnj.supabase.co/storage/v1/object/public/lurnyx-images/training-category-images/2025-07/07/mobile-app-development-frameworks%20Banner.webp",
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          }
      };
      modelBuilder.Entity<TrainingCategory>().HasData(categories);
      #endregion

      #region 3. Seed Trainings
      var trainings = new List<Training> {
          new Training {
              Id = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-1-Programming%20Fundamentals%20with%20Python.jpg",
              Title = "Programming Fundamentals with Python",
              Description = "Start your coding journey with Python, one of the most beginner-friendly languages. This course covers basic syntax, data structures, and problem-solving techniques through hands-on exercises. By the end, you'll be able to write simple programs and understand core programming principles.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = true,
              TrainingCategoryId = 1,
              ViewCount = 245,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-2-Object-Oriented%20Java%20Programming.png",
              Title = "Object-Oriented Java Programming",
              Description = "Learn Java by exploring the core principles of object-oriented programming. This course includes classes, inheritance, interfaces, and abstraction through interactive coding examples.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = true,
              TrainingCategoryId = 1,
              ViewCount = 198,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 3,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-3-Web%20Development%20Essentials.webp",
              Title = "Web Development Essentials",
              Description = "Discover how to build beautiful and responsive websites using HTML, CSS, and JavaScript. This course guides you through layout techniques, styling, DOM manipulation, and project-based learning.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = true,
              TrainingCategoryId = 2,
              ViewCount = 312,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 4,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-4-Introduction%20to%20ASP.NET%20Core.jpg",
              Title = "Introduction to ASP.NET Core",
              Description = "Build robust web applications using ASP.NET Core and the MVC architecture. This course covers routing, controllers, views, and working with databases through Entity Framework.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = true,
              TrainingCategoryId = 2,
              ViewCount = 175,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 5,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-5-Data%20Analysis%20with%20Python%20&%20Pandas.jpg",
              Title = "Data Analysis with Python & Pandas",
              Description = "Dive into data analysis using Python's powerful libraries like pandas and NumPy. Learn how to manipulate, analyze, and visualize real datasets through practical exercises.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = true,
              TrainingCategoryId = 7,
              ViewCount = 204,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 6,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-6-Mobile%20App%20Development%20with%20Flutter.webp",
              Title = "Mobile App Development with Flutter",
              Description = "Learn how to develop cross-platform mobile applications using Flutter and the Dart programming language. This course covers widget trees, layouts, navigation, and state management through hands-on projects and exercises.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = true,
              TrainingCategoryId = 15,
              ViewCount = 189,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 7,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-7-Machine%20Learning%20Foundations.jpg",
              Title = "Machine Learning Foundations",
              Description = "Gain a beginner-friendly introduction to machine learning. Topics include supervised learning, model training, and evaluation using real-world datasets.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = false,
              TrainingCategoryId = 7,
              ViewCount = 150,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 8,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-8-Introduction%20to%20SQL%20&%20Databases.png",
              Title = "Introduction to SQL & Databases",
              Description = "Explore the fundamentals of database design and querying using SQL. This course walks you through data retrieval, joins, filtering, and table relationships.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = false,
              TrainingCategoryId = 5,
              ViewCount = 137,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 9,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-9-Introduction%20to%20Node%20js.png",
              Title = "Introduction to Node.js",
              Description = "Discover how to build scalable back-end applications using Node.js and Express. This course introduces asynchronous programming, RESTful APIs, and database integration with MongoDB.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 2,
              ViewCount = 162,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 10,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-10-Git%20&%20Version%20Control%20Essentials.jpg",
              Title = "Git & Version Control Essentials",
              Description = "Master version control using Git and GitHub. Learn how to track changes, manage branches, resolve merge conflicts, and collaborate on codebases.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = false,
              TrainingCategoryId = 1,
              ViewCount = 221,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 11,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-11-Introduction%20to%20Reactjs.png",
              Title = "Introduction to React.js",
              Description = "Learn to build dynamic web interfaces with React. This course covers components, props, state, and React Hooks through engaging examples and hands-on labs.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = true,
              TrainingCategoryId = 2,
              ViewCount = 247,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 12,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-12-DevOps%20Fundamentals.jpg",
              Title = "DevOps Fundamentals",
              Description = "Explore the key principles of DevOps and modern software delivery. This course covers CI/CD pipelines, Docker containers, infrastructure as code, and basic deployment practices.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 8,
              ViewCount = 132,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 13,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-13-Fundamentals%20of%20UXUI%20Design.jpg",
              Title = "Fundamentals of UX/UI Design",
              Description = "Understand what makes a product user-friendly and visually appealing. This course introduces UX research, wireframing, design systems, and interactive prototyping using Figma and other tools.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = false,
              TrainingCategoryId = 2,
              ViewCount = 148,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 14,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-14-Cybersecurity%20Basics.jpg",
              Title = "Cybersecurity Basics",
              Description = "Learn the foundations of cybersecurity and how to protect digital assets. This course covers encryption, common threats, network vulnerabilities, and security best practices.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = false,
              TrainingCategoryId = 3,
              ViewCount = 121,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 15,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-15-Cloud%20Computing%20with%20AWS.jpg",
              Title = "Cloud Computing with AWS",
              Description = "Get started with Amazon Web Services (AWS) by learning key services such as EC2, S3, and RDS. This course walks you through deployment, storage, and networking basics using real-world use cases.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 6,
              ViewCount = 176,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 16,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-16-Introduction%20to%20Programming.webp",
              Title = "Introduction to Programming",
              Description = "A beginner's guide to the world of programming. This course explores what programming is, how it works, and its impact on modern computing. Gain foundational knowledge to start writing basic code.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = true,
              TrainingCategoryId = 1,
              ViewCount = 142,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 17,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-17-Advanced%20Data%20Science.webp",
              Title = "Advanced Data Science",
              Description = "Build upon your data science skills with topics like machine learning pipelines, model tuning, and deep learning. This course is ideal for learners with prior data experience.",
              Difficulty = TrainingDifficulty.ADVANCED,
              IsFeatured = false,
              TrainingCategoryId = 7,
              ViewCount = 131,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 18,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-18-Cross-Platform%20Mobile%20Development.jpg",
              Title = "Cross-Platform Mobile Development",
              Description = "Learn the fundamentals of developing apps that run across iOS and Android using tools like Flutter and React Native.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 15,
              ViewCount = 168,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 19,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-19-Practical%20Machine%20Learning%20with%20Python.jpg",
              Title = "Practical Machine Learning with Python",
              Description = "Apply machine learning principles using Python. Emphasis on hands-on implementation of classification, clustering, and regression techniques using scikit-learn.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 7,
              ViewCount = 156,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 20,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-20-Web%20Accessibility%20and%20SEO%20Fundamentals.png",
              Title = "Web Accessibility and SEO Fundamentals",
              Description = "Learn how to build inclusive, discoverable websites. This course covers WCAG compliance, screen reader support, semantic HTML, and on-page SEO best practices.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 2,
              ViewCount = 128,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 21,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-21-Algorithms%20and%20Problem%20Solving.jpg",
              Title = "Algorithms and Problem Solving",
              Description = "Strengthen your logical thinking and coding efficiency through foundational algorithms and data structures. This course covers sorting, searching, recursion, and problem-solving strategies commonly used in software engineering. Ideal for those preparing for technical interviews and competitive programming challenges.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 4,
              ViewCount = 110,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 22,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-22-Relational%20Database%20Systems.png",
              Title = "Relational Database Systems",
              Description = "Learn how relational databases manage and store data efficiently. This course introduces schema design, normalization, indexing, and SQL querying techniques. You'll gain practical skills to design, query, and optimize relational databases in real-world applications.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 5,
              ViewCount = 98,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 23,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-23-Agile%20Software%20Development.jpg",
              Title = "Agile Software Development",
              Description = "Explore industry-standard software engineering practices that improve development workflows. This course covers Agile methodologies, Scrum, version control using Git, unit testing, and continuous integration pipelines. Perfect for developers aiming to enhance team collaboration and code quality.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 8,
              ViewCount = 123,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 24,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-24-Introduction%20to%20Computer%20Networks.jpg",
              Title = "Introduction to Computer Networks",
              Description = "Understand the principles behind computer networks and how devices communicate over the internet. Topics include network models, IP addressing, protocols like TCP/IP, routing, and basic network troubleshooting. A great starting point for careers in IT and systems administration.",
              Difficulty = TrainingDifficulty.BEGINNER,
              IsFeatured = false,
              TrainingCategoryId = 9,
              ViewCount = 115,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 25,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-25-IoT%20and%20Embedded%20Systems.jpg",
              Title = "IoT and Embedded Systems",
              Description = "Delve into the world of smart devices and real-time embedded computing. Learn about microcontrollers, sensors, and communication protocols used in the Internet of Things (IoT). This course offers hands-on experience in building connected systems for smart environments.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 10,
              ViewCount = 89,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 26,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-26-Game%20Development%20with%20Unity.jpg",
              Title = "Game Development with Unity",
              Description = "Learn how to create interactive 2D and 3D games using Unity, one of the most popular game engines. This course covers scripting in C#, game physics, animation, and user interface design. Ideal for aspiring game developers who want to bring their ideas to life.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 11,
              ViewCount = 142,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new Training {
              Id = 27,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-27-Quantum%20Computing%20Basics.jpg",
              Title = "Quantum Computing Basics",
              Description = "Explore the revolutionary concepts behind quantum computing. This course introduces qubits, entanglement, quantum gates, and basic quantum algorithms using tools like Qiskit or Q#. No prior experience in quantum physics is required—just curiosity and a willingness to learn.",
              Difficulty = TrainingDifficulty.ADVANCED,
              IsFeatured = false,
              TrainingCategoryId = 12,
              ViewCount = 67,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new Training {
              Id = 28,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-28-Blockchain%20App%20Development.jpg",
              Title = "Blockchain App Development",
              Description = "Build decentralized applications using blockchain technologies such as Ethereum. Learn how smart contracts work, how to write them using Solidity, and how blockchain networks handle consensus and transactions. Designed for developers interested in Web3 and decentralized platforms.",
              Difficulty = TrainingDifficulty.ADVANCED,
              IsFeatured = false,
              TrainingCategoryId = 13,
              ViewCount = 103,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Training {
              Id = 29,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/training-cover-images/2025-07/08/training-29-AR%20VR%20Development%20Fundamentals.jpeg",
              Title = "AR/VR Development Fundamentals",
              Description = "Enter the world of immersive technology through Augmented and Virtual Reality development. This course explores spatial computing, Unity XR toolkit, and user interaction in 3D environments. By the end, you'll be equipped to build engaging AR/VR experiences.",
              Difficulty = TrainingDifficulty.INTERMEDIATE,
              IsFeatured = false,
              TrainingCategoryId = 14,
              ViewCount = 95,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          }
      };
      modelBuilder.Entity<Training>().HasData(trainings);
      #endregion

      #region  4. Seed Topics
      var topics = new List<Topic> {
          // Programming Fundamentals with Python (TrainingId = 1)
          new Topic {
              Id = 1,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-1-What%20is%20Programming.jpg",
              Title = "What is Programming?",
              Description = "Understand the purpose and fundamentals of programming, including what it means to give instructions to a computer.",
              DurationInMinutes = 25,
              TrainingId = 1,
              ViewCount = 87,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new Topic {
              Id = 2,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-2-Variables%20and%20Data%20Types.png",
              Title = "Variables & Data Types",
              Description = "Learn how to store and manipulate data in your programs using different types like integers, strings, and booleans.",
              DurationInMinutes = 34,
              TrainingId = 1,
              ViewCount = 140,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Object-Oriented Java Programming (TrainingId = 2)
          new Topic {
              Id = 6,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-6-Classes%20and%20Objects.jpg",
              Title = "Classes and Objects",
              Description = "Understand the core of object-oriented design by creating and using classes and objects in Java.",
              DurationInMinutes = 35,
              TrainingId = 2,
              ViewCount = 93,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Web Development Essentials (TrainingId = 3)
          new Topic {
              Id = 9,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-9-HTML%20Basics.jpg",
              Title = "HTML Basics",
              Description = "Learn how to structure web content using semantic HTML tags and attributes.",
              DurationInMinutes = 25,
              TrainingId = 3,
              ViewCount = 54,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Introduction to ASP.NET Core (TrainingId = 4)
          new Topic {
              Id = 13,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-13-Understanding%20MVC.jpg",
              Title = "Understanding MVC",
              Description = "Learn the Model-View-Controller pattern and how ASP.NET Core applies it in web development.",
              DurationInMinutes = 60,
              TrainingId = 4,
              ViewCount = 129,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Data Analysis with Python & Pandas (TrainingId = 5)
          new Topic {
              Id = 17,
              Order = 3,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-17-Data%20Visualization.webp",
              Title = "Data Visualization",
              Description = "Create meaningful visualizations with matplotlib and seaborn.",
              DurationInMinutes = 50,
              TrainingId = 5,
              ViewCount = 200,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Mobile App Development with Flutter (TrainingId = 6)
          new Topic {
              Id = 20,
              Order = 3,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-20-State%20Management.png",
              Title = "State Management",
              Description = "Manage UI state using Provider or Riverpod for scalable app architecture.",
              DurationInMinutes = 40,
              TrainingId = 6,
              ViewCount = 177,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Machine Learning Foundations (TrainingId = 7)
          new Topic {
              Id = 22,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-22-Model%20Evaluation.png",
              Title = "Model Evaluation",
              Description = "Learn accuracy, precision, recall, and confusion matrix fundamentals.",
              DurationInMinutes = 35,
              TrainingId = 7,
              ViewCount = 59,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Introduction to SQL & Databases (TrainingId = 8)
          new Topic {
              Id = 25,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-25-Joins%20and%20Relationships.png",
              Title = "Joins and Relationships",
              Description = "Combine data across tables using inner, outer, and self joins.",
              DurationInMinutes = 40,
              TrainingId = 8,
              ViewCount = 133,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Introduction to Node.js (TrainingId = 9)
          new Topic {
              Id = 28,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-28-Building%20RESTful%20APIs.png",
              Title = "Building RESTful APIs",
              Description = "Design scalable web APIs using Express and middleware.",
              DurationInMinutes = 45,
              TrainingId = 9,
              ViewCount = 104,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Git & Version Control Essentials (TrainingId = 10)
          new Topic {
              Id = 31,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-31-Branching%20and%20Merging.webp",
              Title = "Branching and Merging",
              Description = "Work with branches, resolve merge conflicts, and understand version history.",
              DurationInMinutes = 35,
              TrainingId = 10,
              ViewCount = 167,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Introduction to React.js (TrainingId = 11)
          new Topic {
              Id = 34,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-34-React%20State%20and%20Props.png",
              Title = "React State and Props",
              Description = "Understand data flow in React using props and manage local state.",
              DurationInMinutes = 35,
              TrainingId = 11,
              ViewCount = 161,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // DevOps Fundamentals (TrainingId = 12)
          new Topic {
              Id = 37,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-37-Docker%20Containers.jpg",
              Title = "Docker Containers",
              Description = "Understand containerization with Docker and how it simplifies deployment.",
              DurationInMinutes = 40,
              TrainingId = 12,
              ViewCount = 128,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Cybersecurity Basics (TrainingId = 14)
          new Topic {
              Id = 43,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-43-Authentication%20and%20Encryption.png",
              Title = "Authentication and Encryption",
              Description = "Learn about password protocols, 2FA, and data encryption methods.",
              DurationInMinutes = 35,
              TrainingId = 14,
              ViewCount = 128,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Cloud Computing with AWS (TrainingId = 15)
          new Topic {
              Id = 45,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-45-AWS%20Core%20Services.webp",
              Title = "AWS Core Services",
              Description = "Learn about EC2, S3, and RDS with use case demonstrations.",
              DurationInMinutes = 40,
              TrainingId = 15,
              ViewCount = 119,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Advanced Data Science (TrainingId = 17)
          new Topic {
              Id = 50,
              Order = 3,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-50-Deep%20Learning%20Introduction.jpg",
              Title = "Deep Learning Introduction",
              Description = "Learn the basics of neural networks and deep learning concepts.",
              DurationInMinutes = 50,
              TrainingId = 17,
              ViewCount = 120,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Cross-Platform Mobile Development (TrainingId = 18)
          new Topic {
              Id = 53,
              Order = 3,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-53-App%20Deployment.png",
              Title = "App Deployment",
              Description = "Learn how to publish apps to the App Store and Google Play.",
              DurationInMinutes = 40,
              TrainingId = 18,
              ViewCount = 125,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Practical Machine Learning with Python (TrainingId = 19)
          new Topic {
              Id = 56,
              Order = 3,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-56-Unsupervised%20Learning.jpg",
              Title = "Unsupervised Learning",
              Description = "Explore clustering methods like K-Means and DBSCAN.",
              DurationInMinutes = 45,
              TrainingId = 19,
              ViewCount = 132,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Algorithms and Problem Solving (TrainingId = 21)
          new Topic {
              Id = 60,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-60-Sorting%20Algorithms.webp",
              Title = "Sorting Algorithms",
              Description = "Learn bubble, merge, and quick sort with practical coding examples.",
              DurationInMinutes = 35,
              TrainingId = 21,
              ViewCount = 126,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Relational Database Systems (TrainingId = 22)
          new Topic {
              Id = 63,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-63-Normalization%20Rules.jpg",
              Title = "Normalization Rules",
              Description = "Apply normalization techniques to reduce data redundancy.",
              DurationInMinutes = 30,
              TrainingId = 22,
              ViewCount = 109,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Agile Software Development (TrainingId = 23)
          new Topic {
              Id = 66,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-66-Scrum%20Framework.webp",
              Title = "Scrum Framework",
              Description = "Understand the roles, ceremonies, and artifacts in Scrum.",
              DurationInMinutes = 30,
              TrainingId = 23,
              ViewCount = 110,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Introduction to Computer Networks (TrainingId = 24)
          new Topic {
              Id = 69,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-69-OSI%20Model.png",
              Title = "OSI Model",
              Description = "Study the 7-layer OSI model and functions of each layer.",
              DurationInMinutes = 35,
              TrainingId = 24,
              ViewCount = 116,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // IoT and Embedded Systems (TrainingId = 25)
          new Topic {
              Id = 72,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-72-Microcontroller%20Basics.webp",
              Title = "Microcontroller Basics",
              Description = "Get hands-on with devices like Arduino and ESP32.",
              DurationInMinutes = 35,
              TrainingId = 25,
              ViewCount = 111,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // Game Development with Unity (TrainingId = 26)
          new Topic {
              Id = 76,
              Order = 2,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-76-Player%20Input%20and%20Movement.jpg",
              Title = "Player Input and Movement",
              Description = "Implement controls for character movement and actions.",
              DurationInMinutes = 40,
              TrainingId = 26,
              ViewCount = 115,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },

          // Quantum Computing Basics (TrainingId = 27)
          new Topic {
              Id = 78,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-78-Qubits%20and%20Superposition.png",
              Title = "Qubits and Superposition",
              Description = "Understand quantum states and how qubits differ from bits.",
              DurationInMinutes = 30,
              TrainingId = 27,
              ViewCount = 88,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },

          // Blockchain App Development (TrainingId = 28)
          new Topic {
              Id = 81,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-81-Smart%20Contract%20Design.jpg",
              Title = "Smart Contract Design",
              Description = "Build reusable and secure smart contracts using Solidity.",
              DurationInMinutes = 40,
              TrainingId = 28,
              ViewCount = 118,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },

          // AR/VR Development Fundamentals (TrainingId = 29)
          new Topic {
              Id = 84,
              Order = 1,
              CoverImageUrl = "https://obsdbfqybmsyxlhkkxhc.supabase.co/storage/v1/object/public/lurnyx-images/topic-cover-images/2025-07/07/topic-84-Unity%20XR%20Setup.png",
              Title = "Unity XR Setup",
              Description = "Set up Unity XR plugins for AR/VR development.",
              DurationInMinutes = 35,
              TrainingId = 29,
              ViewCount = 108,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          }
      };
      modelBuilder.Entity<Topic>().HasData(topics);
      #endregion

      #region 5. Seed Resource Materials
      var resources = new List<ResourceMaterial> {
          new ResourceMaterial {
              Id = 1,
              Name = "Introduction to Computers & Programming",
              Metadata = "PDF, 2 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-1-Introduction%20to%20Computers%20&%20Programming.pdf",
              FileType = "PDF",
              FileSize = 350,
              TopicId = 1,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 2,
              Name = "Variables & Data Types (Python PDF)",
              Metadata = "PDF, ~10 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-2-Variables%20&%20Data%20Types%20(Python%20PDF).pdf",
              FileType = "PDF",
              FileSize = 200,
              TopicId = 2,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new ResourceMaterial {
              Id = 3,
              Name = "Control Structures",
              Metadata = "PDF, ~15 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-3-Control%20Structures.pdf",
              FileType = "PDF",
              FileSize = 600,
              TopicId = 6,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new ResourceMaterial {
              Id = 4,
              Name = "Functions & Modular Programming (BTU PDF)",
              Metadata = "PDF, ~8 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-4-Functions%20&%20Modular%20Programming%20(BTU%20PDF).pdf",
              FileType = "PDF",
              FileSize = 300,
              TopicId = 9,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 5,
              Name = "Error Handling & Defensive Programming (BYU PDF)",
              Metadata = "PDF, ~12 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-5-Error%20Handling%20&%20Defensive%20Programming%20(BYU%20PDF).pdf",
              FileType = "PDF",
              FileSize = 400,
              TopicId = 13,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new ResourceMaterial {
              Id = 6,
              Name = "Classes & Objects (GMU CS slides)",
              Metadata = "PDF, ~15 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-6-Classes%20&%20Objects%20(GMU%20CS%20slides).pdf",
              FileType = "PDF",
              FileSize = 512,
              TopicId = 17,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new ResourceMaterial {
              Id = 7,
              Name = "Inheritance & Polymorphism (SMU Lecture)",
              Metadata = "PDF, ~20 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-7-Inheritance%20&%20Polymorphism%20(SMU%20Lecture).pdf",
              FileType = "PDF",
              FileSize = 1024,
              TopicId = 20,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 8,
              Name = "Abstract Classes & Interfaces (UMD slides)",
              Metadata = "PDF, ~49 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-8-Abstract%20Classes%20&%20Interfaces%20(UMD%20slides).pdf",
              FileType = "PDF",
              FileSize = 0, // Missing in original data
              TopicId = 22,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new ResourceMaterial {
              Id = 9,
              Name = "HTML Tutorial (Tutorialspoint)",
              Metadata = "PDF, ~200 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-9-HTML%20Tutorial%20(Tutorialspoint).pdf",
              FileType = "PDF",
              FileSize = 0, // Missing in original data
              TopicId = 25,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new ResourceMaterial {
              Id = 10,
              Name = "CSS Styling Techniques (Stanford CS)",
              Metadata = "PDF, ~30 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-10-CSS%20Styling%20Techniques%20(Stanford%20CS).pdf",
              FileType = "PDF",
              FileSize = 800,
              TopicId = 28,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 11,
              Name = "JavaScript Fundamentals - TutorialsPoint Guide",
              Metadata = "PDF, ~250 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-11-JavaScript%20Fundamentals%20%20(TutorialsPoint%20Guide).pdf",
              FileType = "PDF",
              FileSize = 0, // Missing in original data
              TopicId = 31,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new ResourceMaterial {
              Id = 12,
              Name = "JavaScript Handbook - Edu-9",
              Metadata = "PDF, ~150 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-12-JavaScript%20Handbook.pdf",
              FileType = "PDF",
              FileSize = 0, // Missing in original data
              TopicId = 34,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new ResourceMaterial {
              Id = 13,
              Name = "JavaScript for Absolute Beginners - Pepa PDF",
              Metadata = "PDF, ~80 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-13-JavaScript%20for%20Absolute%20Beginners%20(Pepa%20PDF).pdf",
              FileType = "PDF",
              FileSize = 7382, // Missing in original data
              TopicId = 37,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 14,
              Name = "Getting Started with Programming - Dave Gray Video",
              Metadata = "Video, ~15 min",
              FileAccessUrl = "https://www.youtube.com/watch?v=8Ze0b2VvwHQ",
              FileType = "URL",
              FileSize = 0, // Video size not provided
              TopicId = 43,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new ResourceMaterial {
              Id = 15,
              Name = "Getting Started with ASP.NET Core - Tutorialspoint PDF",
              Metadata = "PDF, ~150 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-15-Getting%20Started%20with%20ASP.NET%20Core%20(Tutorialspoint%20PDF).pdf",
              FileType = "PDF",
              FileSize = 250,
              TopicId = 45,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new ResourceMaterial {
              Id = 16,
              Name = "Understanding MVC (TutorialsPoint PDF)",
              Metadata = "PDF, ~40 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-16-Understanding%20MVC%20(TutorialsPoint%20PDF).pdf",
              FileType = "PDF",
              FileSize = 0, // Missing in original data
              TopicId = 66,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 17,
              Name = "Getting Started - MVC Architecture (CSU Ohio PDF)",
              Metadata = "PDF, ~10 pages",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-17-Getting%20Started%20MVC%20Architecture%20(CSU%20Ohio%20PDF).pdf",
              FileType = "PDF",
              FileSize = 200,
              TopicId = 69,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new ResourceMaterial {
              Id = 18,
              Name = "Working with Data - IBM Data Analyst Course (YouTube video)",
              Metadata = "Video, ~1 hr",
              FileAccessUrl = "https://www.youtube.com/watch?v=1PAy6d16ADQ",
              FileType = "URL",
              FileSize = 0, // Video size not provided
              TopicId = 72,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new ResourceMaterial {
              Id = 19,
              Name = "Introduction to Pandas (PDF Slides)",
              Metadata = "PPT, ~30 slides",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-19-Introduction%20to%20Pandas%20(PDF%20Slides).pdf",
              FileType = "PDF",
              FileSize = 0, // Missing in original data
              TopicId = 81,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 2,
              UpdatedBy = 2
          },
          new ResourceMaterial {
              Id = 20,
              Name = "Pandas Cheat Sheet - Quick Reference",
              Metadata = "PDF, 1 page",
              FileAccessUrl = "https://obsdbfqybmsyxlhkkxhc.storage.supabase.co/v1/object/public/lurnyx-files/resource-materials/2025-07/08/rm-20-Pandas%20Cheat%20Sheet.pdf",
              FileType = "PDF",
              FileSize = 150,
              TopicId = 84,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          }
      };
      modelBuilder.Entity<ResourceMaterial>().HasData(resources);
      #endregion

      #region  6. Seed Training Ratings
      var ratings = new List<TrainingRating> {
          new TrainingRating {
              Id = 1,
              Rating = 5,
              Comments = "Excellent course for beginners! The Python examples were clear and practical.",
              TrainingId = 1,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 2,
              Rating = 4,
              Comments = "Great content, but some exercises could be more challenging.",
              TrainingId = 1,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 3,
              Rating = 5,
              Comments = "Perfect introduction to Java OOP concepts. The instructor explains complex topics simply.",
              TrainingId = 2,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 4,
              Rating = 3,
              Comments = "Good material but the pace was too fast in some sections.",
              TrainingId = 2,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 5,
              Rating = 5,
              Comments = "Best web development course I've taken! Loved the hands-on projects.",
              TrainingId = 3,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 6,
              Rating = 4,
              Comments = "Very comprehensive, though the CSS module could use more modern techniques.",
              TrainingId = 3,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 7,
              Rating = 5,
              Comments = "ASP.NET Core explained perfectly. The MVC examples were especially helpful.",
              TrainingId = 4,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 8,
              Rating = 4,
              Comments = "Great course, but would benefit from more real-world application examples.",
              TrainingId = 4,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 9,
              Rating = 5,
              Comments = "Pandas is now my favorite data analysis tool thanks to this course!",
              TrainingId = 5,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 10,
              Rating = 4,
              Comments = "Excellent content, though some datasets were too simplistic.",
              TrainingId = 5,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 11,
              Rating = 5,
              Comments = "Flutter makes mobile development so much easier. Great tutorials!",
              TrainingId = 6,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 12,
              Rating = 3,
              Comments = "Good introduction but needs more coverage of state management solutions.",
              TrainingId = 6,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 13,
              Rating = 4,
              Comments = "Solid ML foundations course. The regression section was particularly strong.",
              TrainingId = 7,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 14,
              Rating = 2,
              Comments = "Some concepts weren't explained clearly enough for beginners.",
              TrainingId = 7,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 15,
              Rating = 5,
              Comments = "SQL has never been this easy to understand. Perfect for database beginners!",
              TrainingId = 8,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 16,
              Rating = 4,
              Comments = "Good coverage of basics, would love an advanced sequel course.",
              TrainingId = 8,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 17,
              Rating = 5,
              Comments = "Node.js finally makes sense! The async programming explanation was gold.",
              TrainingId = 9,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 18,
              Rating = 3,
              Comments = "Decent but could use more practical API building exercises.",
              TrainingId = 9,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 19,
              Rating = 5,
              Comments = "Git is no longer scary! The branching/merging examples were lifesavers.",
              TrainingId = 10,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 20,
              Rating = 4,
              Comments = "Very useful, though some advanced GitHub features weren't covered.",
              TrainingId = 10,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 21,
              Rating = 5,
              Comments = "React clicked for me after this course. The state management section was perfect.",
              TrainingId = 11,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 22,
              Rating = 4,
              Comments = "Great introduction, but needs more real-world project examples.",
              TrainingId = 11,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 23,
              Rating = 5,
              Comments = "DevOps concepts finally made clear. The CI/CD pipeline walkthrough was excellent.",
              TrainingId = 12,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 24,
              Rating = 3,
              Comments = "Good overview but too theoretical. Needs more hands-on labs.",
              TrainingId = 12,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 25,
              Rating = 4,
              Comments = "UX principles well explained. The wireframing exercises were particularly valuable.",
              TrainingId = 13,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 26,
              Rating = 5,
              Comments = "Essential cybersecurity knowledge presented in an accessible way.",
              TrainingId = 14,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 27,
              Rating = 4,
              Comments = "AWS basics covered well, though some newer services weren't included.",
              TrainingId = 15,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          },
          new TrainingRating {
              Id = 28,
              Rating = 5,
              Comments = "Advanced topics made approachable. The deep learning intro was brilliant.",
              TrainingId = 17,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 5,
              UpdatedBy = 5
          },
          new TrainingRating {
              Id = 29,
              Rating = 4,
              Comments = "Great comparison of native vs hybrid approaches. More code examples would help.",
              TrainingId = 18,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 3,
              UpdatedBy = 3
          },
          new TrainingRating {
              Id = 30,
              Rating = 5,
              Comments = "Machine learning with Python finally makes sense! The classification examples were perfect.",
              TrainingId = 19,
              CreatedAt = now,
              UpdatedAt = now,
              CreatedBy = 4,
              UpdatedBy = 4
          }
      };
      modelBuilder.Entity<TrainingRating>().HasData(ratings);
      #endregion
    }
  }
}