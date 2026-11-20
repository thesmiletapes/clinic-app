INSERT INTO users
    (last_name, first_name, middle_name, birth_date, phone, email,
     login, password_hash, role)
VALUES
    ('Бедин','Владислав','Алексеевич','2005-01-01','+79001112233',
     'patient1@clinic.ru','patient1','$2a$11$SsyKLJ/diN.nR.W0Z8XyWefVWMDtUekEXPXHVKj/c3h8xXESuQHme','patient'),

    ('Петрова','Мария','Сергеевна','1990-07-22','+79004445566',
     'patient2@clinic.ru','patient2','$2a$11$SsyKLJ/diN.nR.W0Z8XyWefVWMDtUekEXPXHVKj/c3h8xXESuQHme','patient'),

    ('Админ','Админ','Админович',NULL,NULL,
     'admin@clinic.ru','admin','$2a1111J/Xb9lu17F0y3gq5.scGreZZ7i87m2rXdH3ShhcwgfO15cl8fcl8S','admin');

INSERT INTO services (name, category, description, price, duration_min, photo_path)
VALUES
    ('Терапия','Терапевтические услуги','Первичный приём терапевта, осмотр, консультация',
     1500.00, 30, 'Assets/Images/Services/therapy.jpg'),

    ('Стоматология','Стоматология','Профессиональная гигиена полости рта',
     3000.00, 60, 'Assets/Images/Services/dentistry.jpg'),

    ('Кардиология','Кардиология','Консультация кардиолога, расшифровка ЭКГ',
     2500.00, 45, 'Assets/Images/Services/cardiology.jpg'),

    ('Массаж','Физиотерапия','Лечебный массаж спины, курс',
     2000.00, 60, 'Assets/Images/Services/massage.jpg'),

    ('Анализы крови','Лаборатория','Общий анализ крови, биохимия',
     800.00, 15, 'Assets/Images/Services/analysis.jpg');

INSERT INTO doctors
    (last_name, first_name, middle_name, specialty, qualification,
     experience_years, description, photo_path)
VALUES
    ('Иванов','Сергей','Петрович','Терапевт','Врач высшей категории',
     15, 'Опытный терапевт, специалист по внутренним болезням',
     'Assets/Images/Doctors/ivanov_doctor.jpg'),

    ('Петрова','Анна','Ивановна','Стоматолог','Врач первой категории',
     8, 'Стоматолог-терапевт, эстетическая реставрация',
     'Assets/Images/Doctors/petrova_doctor.jpg'),

    ('Сидоров','Алексей','Михайлович','Кардиолог','Кандидат медицинских наук',
     20, 'Специалист по сердечно-сосудистым заболеваниям',
     'Assets/Images/Doctors/sidorov_doctor.jpg'),

    ('Кузнецова','Елена','Владимировна','Массажист','Специалист по лечебному массажу',
     10, 'Мастер лечебного и расслабляющего массажа',
     'Assets/Images/Doctors/kuznetsova_doctor.jpg');

INSERT INTO doctor_services (doctor_id, service_id) VALUES
    (1,1),
    (1,5),
    (2,2),
    (3,3),
    (4,4);

INSERT INTO schedules (doctor_id, work_date, work_time, is_available)
VALUES
    (1, CURRENT_DATE + 1, '09:00', TRUE),
    (1, CURRENT_DATE + 1, '10:00', TRUE),
    (2, CURRENT_DATE + 2, '11:00', TRUE),
    (3, CURRENT_DATE + 2, '14:00', TRUE),
    (4, CURRENT_DATE + 3, '15:00', TRUE),
    (2, CURRENT_DATE + 3, '16:00', TRUE),
    (3, CURRENT_DATE + 4, '10:00', TRUE);