# Practica_Hohlova_done.pkt: готовый файл Packet Tracer

Файл сделан из `Practica_Hohlova.pkt` (Packet Tracer 8.2.2). Топология, координаты, кабели и все 34 устройства остались те же, добавлены только настройки.

## Что в файле настроено
- **Router0 (hostname R1):** Fa0/0 включён, подинтерфейсы Fa0/0.10/.20/.30/.40 (dot1Q, шлюзы 192.168.X.1); DHCP-пулы BUH/SALES/IT (исключены .1–.9, option 150 → 192.168.40.1); CME `telephony-service` (source 192.168.40.1:2000), `ephone-dn` 1001/2001/3001; `ephone 1–3` привязаны по MAC: IP Phone0 → 1001 (бухгалтерия), IP Phone1 → 2001 (продажи), IP Phone2 → 3001 (IT).
- **Switch0 (SW0) и Switch1 (SW1):** VLAN 10 BUH, 20 SALES, 30 IT, 40 SERVERS, 99 NATIVE (в базе VLAN устройства); Rapid-PVST (корень SW0, приоритет 4096; у SW1 8192); EtherChannel Po1 по LACP (Fa0/1–2, `channel-group 1 mode active`, trunk, native 99); SW0 Fa0/3 — trunk к R1; порты доступа по отделам с portfast; неиспользуемые порты в VLAN 99 и выключены.
- **ПК (12 шт.), принтеры (2), ноутбуки (10):** включён режим DHCP. У ноутбуков Wi-Fi `Office_WiFi`/WPA2-PSK, как было.
- **Серверы:** статика без изменений: 192.168.40.10 и 192.168.40.11, маска /24, шлюз 192.168.40.1; порты SW0 Fa0/6–7 в VLAN 40.
- Running-config и startup-config одинаковые, так что настройки сохранятся и после перезагрузки устройства.
- Удалены дубли подписей «Бухгалтерия» и «Серверная», осталось по одной.

## Как проверить после открытия
1. Откройте файл и подождите 30–60 секунд, пока сойдутся STP и LACP (линки станут зелёными). Можно нажать «Fast Forward Time».
2. **R1:** `show ip interface brief` (Fa0/0.10–.40 up/up), `show ip dhcp binding`, `show ephone registered`.
3. **SW0/SW1:** `show etherchannel summary` → `Po1(SU) LACP Fa0/1(P) Fa0/2(P)`; `show vlan brief`; `show interfaces trunk`.
4. **ПК:** Desktop → Command Prompt → `ipconfig`. Если адреса нет, выполните `ipconfig /renew` или в IP Configuration переключите Static → DHCP.
5. **Телефоны:** вкладка GUI. Если статус не Registered, выключите и включите телефон (кнопка питания на вкладке Physical) или подождите.

## Что Packet Tracer может не подхватить сразу и как это исправить
| Симптом | Причина | Что сделать |
|---|---|---|
| ПК, принтер или ноутбук без адреса (169.254.x.x) | DHCP-клиент запросил адрес раньше, чем поднялись trunk и LACP | `ipconfig /renew` или Static → DHCP в IP Configuration; у ноутбука PC Wireless → Connect |
| Телефон не Registered | телефон загрузился до DHCP/CME | выключить и включить питание телефона; на R1 `show ephone` |
| Устройство показывает заводской конфиг (hostname Router/Switch) | версия PT не применила сохранённый конфиг | вставить в CLI конфиг из `configs/1_Router0_R1.txt`, `2_Switch0_SW0.txt`, `3_Switch1_SW1.txt` (от `enable` до `write memory`) |
| Нет VLAN 10–99 в `show vlan brief` | не прочиталась база VLAN | на SW0 и SW1: `conf t` → `vlan 10` `name BUH` … `vlan 99` `name NATIVE` → `end` → `wr` |
| Po1 не (SU) | не поднялся LACP | `show etherchannel summary`; на обоих коммутаторах `interface range fa0/1 - 2` → `shutdown` → `no shutdown` |
| Файл не открывается («not compatible»/«corrupted») | открыт в версии PT ниже 8.2.2 | откройте в PT 8.2.2 или новее; если не помогло — исходный `Practica_Hohlova.pkt` и вставка конфигов в CLI |

## Как файл собран (для проверки)
- `.pkt` расшифрован так же, как это делает Packet Tracer: обфускация → Twofish-EAX (ключ 0x89×16, nonce 0x10×16) → XOR-слой → qCompress (4 байта размера + zlib). Тег EAX проверяется.
- XML правился точечно, на уровне текста, без пересериализации: заменены `RUNNINGCONFIG`/`STARTUPCONFIG` у трёх устройств, `SYS_NAME`, `POWER` портов (Fa0/0 R1 включён, неиспользуемые порты коммутаторов выключены), `VLANS`, у конечных устройств `PORT_DHCP_ENABLE`=true и запись `DHCP_CLIENT`. Формат строк конфигов взят из того, как PT 8.x сам сохраняет `show running-config` (сверено с корпусом из 950 реальных .pkt/.pka: 53 из 55 сигнатур команд встречаются в файлах, сохранённых самим PT; 2 оставшиеся — стандартные: `spanning-tree vlan <список> priority` и исходная строка `license udi`).
- Проверка: исходный файл → decode → encode даёт **байт-в-байт тот же файл**; decode(done.pkt) байт-в-байт совпадает с изменённым XML; XML корректный; 34 устройства и 23 кабеля, SAVE_REF_ID уникальны. Независимый декодер `pkt_core` (packet-tracer-pkt-format) тоже открывает файл и проверяет тег. Лог — `tools/verify_log.txt`, скрипты — `tools/`.
- Ограничение: сам Packet Tracer на моей машине не запускался, поэтому загрузку в GUI я не проверял.
