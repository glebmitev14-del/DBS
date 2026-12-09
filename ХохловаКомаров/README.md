# УП.01 «Проектирование и настройка локальной сети малого офиса» — вариант 2

Руководитель практики: Е.Е. Хохлова, группа СА-24.

## Состав папки

| Файл | Что это |
|---|---|
| `Practica_Hohlova_v2_PT8.2.2.pkt` | проект Cisco Packet Tracer **8.2.2** (44 устройства, 33 кабеля), все конфиги уже внутри (running = startup) |
| `Otchet_UP01_variant2.docx` / `.pdf` | отчёт (10 стр.), красные пометки показывают, куда вставить скриншоты 1.3–1.13 |
| `configs/1_GW-Office.txt`, `2_CoreSW.txt`, `3_AccSW-IT.txt` | полные конфигурации маршрутизатора и коммутаторов |
| `drawio/logical_network_v2.drawio` + `.png` | логическая схема (рисунок 1.2) |
| `drawio/office_floor_plan_v2.drawio` + `.png` | план этажа, физическая топология (рисунок 1.1) |
| `drawio/drawio_links.txt` | ссылки для открытия схем на app.diagrams.net |
| `layout_preview.png` | как расставлены устройства в логическом окне .pkt |

## План сети

| VLAN | Имя | Подсеть | Шлюз (GW-Office) | Адреса |
|---|---|---|---|---|
| 11 | FINANCE (бухгалтерия) | 172.16.11.0/24 | 172.16.11.254 | DHCP POOL-FIN (.1–.199) |
| 21 | SALES-DEPT (продажи, Wi-Fi) | 172.16.21.0/24 | 172.16.21.254 | DHCP POOL-SALES |
| 31 | IT-DEPT | 172.16.31.0/24 | 172.16.31.254 | DHCP POOL-IT |
| 41 | SERVER-FARM | 172.16.41.0/28 | 172.16.41.14 | FileSrv .5, MailSrv .6 (статически) |
| 150 | VOIP | 172.16.150.0/24 | 172.16.150.254 | DHCP POOL-VOIP + option 150 |
| 999 | NATIVE-999 | — | — | native VLAN магистралей |

* GW-Office Fa0/1 → CoreSW Gi0/1 (trunk 802.1Q), подынтерфейсы .11/.21/.31/.41/.150, .999 native. Fa0/0 выключен.
* CoreSW Fa0/23–24 ⇄ AccSW-IT Fa0/23–24: **Port-channel 2, PAgP** (CoreSW `desirable`, AccSW-IT `auto`).
* Rapid-PVST, корень CoreSW (priority 8192), AccSW-IT 16384. На портах доступа portfast + bpduguard.
* Wi-Fi: SALES-AP (CoreSW Fa0/10), SSID **SalesNet-5**, WPA2-PSK, ключ **Wlan#2026sale**.
* Телефония CME на GW-Office (172.16.150.254:2000): бухгалтерия 101–104, продажи 201, IT 301–308.

## Как проверить (команды, которые работают в PT 8.2.2)

После открытия файла подождите 1–2 минуты (или нажмите Fast Forward Time), чтобы прошли STP, DHCP и регистрация телефонов. В CLI сначала `enable`.

1. **Связность в отделе:** BUH-WS01 → Command Prompt → `ipconfig`, затем `ping <адрес BUH-WS02>`.
2. **Между отделами:** IT-WS01 → `ping 172.16.31.254`, `ping <адрес BUH-WS01>`.
3. **EtherChannel:** CoreSW → `show etherchannel summary` (Po2(SU), PAgP, Fa0/23(P), Fa0/24(P)); `show etherchannel port-channel`.
   *`show lacp neighbor` здесь не подходит (канал на PAgP); `show pagp neighbor` в PT может не поддерживаться.*
4. **Отказоустойчивость:** BUH-WS01 → `ping -t <адрес IT-WS01>`, удалить кабель Fa0/23 (или `interface fa0/23` → `shutdown` на CoreSW); ping продолжается, в `show etherchannel summary` Fa0/23(D), Po2(SU).
5. **DHCP:** `ipconfig` на BUH-WS01, IT-WS01, SALES-NB01; на GW-Office `show ip dhcp binding`.
6. **Wi-Fi:** SALES-NB01 → `ping 172.16.21.254`, `ping 172.16.41.5`.
7. **Телефоны:** GW-Office → `show ephone` (не `show ephone registered`); вкладка GUI телефонов — на экране номер. Звонок: BUH-TEL101 набирает `301`, IT-TEL301 набирает `201`.

Если ПК показывает адрес 169.254.x.x — Desktop → IP Configuration → переключить Static → DHCP.
