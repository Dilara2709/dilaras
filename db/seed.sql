-- Справочник типов вагонов
INSERT INTO carriages (id, name, type) VALUES
  (1, 'Плацкарт', 'economy'),
  (2, 'Купе', 'comfort'),
  (3, 'СВ', 'business'),
  (4, 'Тихий вагон', 'quiet');

-- Пользователи с хэшами паролей PBKDF2
INSERT INTO users (id, login, full_name, role, password_hash) VALUES
  (1, 'ivan_p', 'Иванов Иван', 'passenger',
   'AQAAAAIAAYagAAAAEIcmV9MJFEEY6t3/QWXweXP0BUO52SZp/5uMmq9+xwwWeZ4zlTsZJ3zL1H5OwdTfKQ=='),

  (2, 'petrova_a', 'Петрова Анна', 'passenger',
   'AQAAAAIAAYagAAAAEHqlJBS1GAxFhI53B6MhnqN8i7aBVcCwaowXHOh3LRv8vNXx9llp05CxrmEkrlouuw=='),

  (3, 'sidorov_k', 'Сидоров Константин', 'conductor',
   'AQAAAAIAAYagAAAAEH/xFICwJ19jULToasvxxQMUvJGEXe7/tgAnWfurxJK3wQshpPzJtwL9X+6lN6SS9A=='),

  (4, 'admin', 'Администратор', 'admin',
   'AQAAAAIAAYagAAAAEBQhgd/pyQNAzm6iQE2HYcyVmSKKbyT1kvGSWMHT0JOEbUM+aFR2LqfQ/uVth5Odjw==');

-- Поездки — представлены все четыре статуса
-- Номер формируется в едином формате П-0001
INSERT INTO trips (
  id, number, title, description, carriage_id,
  status, created_by_user_id, assignee_user_id
) VALUES
  (1, 'П-0001', 'Москва — Казань',
   'Ночной поезд, 12 часов в пути. Ищу попутчиков для настольных игр.',
   2, 'New', 1, NULL),

  (2, 'П-0002', 'Санкт-Петербург — Москва',
   'Дневной экспресс, 4 часа. Тихий вагон, просьба не беспокоить.',
   4, 'InProgress', 2, 3),

  (3, 'П-0003', 'Москва — Владивосток',
   'Двухдневный маршрут, хочу найти попутчиков для шахмат.',
   1, 'Closed', 1, 3),

  (4, 'П-0004', 'Сочи — Москва',
   'Отменена из-за погодных условий.',
   3, 'Cancelled', 2, NULL);

-- Синхронизация последовательностей идентификаторов
SELECT setval(
  pg_get_serial_sequence('trips', 'id'),
  (SELECT MAX(id) FROM trips)
);

SELECT setval(
  pg_get_serial_sequence('carriages', 'id'),
  (SELECT MAX(id) FROM carriages)
);

SELECT setval(
  pg_get_serial_sequence('users', 'id'),
  (SELECT MAX(id) FROM users)
);