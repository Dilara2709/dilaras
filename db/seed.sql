
-- Справочник типов вагонов
INSERT INTO carriages (id, name, type) VALUES
  (1, 'Плацкарт', 'economy'),
  (2, 'Купе', 'comfort'),
  (3, 'СВ', 'business'),
  (4, 'Тихий вагон', 'quiet');

-- Пользователи
INSERT INTO users (id, login, full_name, role) VALUES
  (1, 'ivan_p', 'Иванов Иван', 'passenger'),
  (2, 'petrova_a', 'Петрова Анна', 'passenger'),
  (3, 'sidorov_k', 'Сидоров Константин', 'conductor'),
  (4, 'admin', 'Администратор', 'admin');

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
