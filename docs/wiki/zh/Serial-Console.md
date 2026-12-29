# 串口命令通道（Serial Console）

板子自带 Type-C（CH340C）串口，默认只输出 ESPHome 日志。
启用本功能后，同一根串口上同时支持一行一条的文本命令，可在不联网的情况下查询状态、
控制风扇和修改温控参数。

## 硬件与连接

- USB 线必须是 **USB-A 转 Type-C 数据线**：这块板子的 Type-C 座没有 5.1kΩ CC 下拉电阻，
  C 转 C 线完全不会枚举
- 串口参数：**115200 8N1**，一行一条，`\n` 结尾，大小写不敏感
- 命令与日志共用同一串口；回复统一带 `[serial]` 日志标签，例如：

  ```
  [12:34:56][I][serial:123]: PONG
  ```

## 命令

| 发送 | 回复 | 说明 |
|:-----|:-----|:-----|
| `ping` | `PONG` | 握手 |
| `status` | `S f1=1,50,1815 f2=0,0,0 f3=0,0,0 f4=0,0,0` | 每路：开(1/0), 百分比, 转速 |
| `temps` | `T a=23.5 b=na c=na d=na` | 四路温度，未接传感器为 `na` |
| `info` | `I up=1234 rssi=-68` | 运行秒数、WiFi 信号强度 |
| `cfg 1` | `C 1 src=1 tmin=30 tmax=50 fmin=0 fmax=100` | 单路温控参数 |
| `set 1 src 2` | `OK set 1 src=2` | `src`：0=未绑定，1–4=温度 A–D |
| `set 1 tmin 35` | `OK set 1 tmin=35` | 也支持 `tmax` / `fmin` / `fmax` |
| `f1 50` | `OK f1=50` | 风扇 1 设为 50% |
| `f1 0` | `OK f1=off` | 0% 等价于断电停转 |
| `f1 on` | `OK f1=100` | 风扇 1 开满 |
| `f1 off` | `OK f1=off` | 风扇 1 断电停转 |
| `help` | 命令列表 | |

错误统一返回 `ERR ...`，不会静默失败。例如：`ERR unknown: xxx`、
`ERR f1: need 0-100 / on / off`、`ERR set 1 src: need 0-4`、
`ERR set 1 tmin: bad number`、`ERR set 1 tmin: range 10-60`、
`ERR key: src|tmin|tmax|fmin|fmax`。

## 实现说明

- `uart:` 只声明 RX（GPIO3）、不声明 TX。ESPHome 的 ESP-IDF UART 实现会跳过 logger
  占用的 UART0，自动使用 UART1，再通过 GPIO 矩阵把 RX 路由到 GPIO3，
  因此日志输出与命令输入互不冲突
- 解析器放在 `interval: 50ms` 的 lambda 中，逐字节读入缓冲区，按 `\n` 切行、空格分词，
  再调用现有 `Fan` / `Number` / `Select` 实体的 `make_call()` API
- 不新增/修改任何实体，不影响 web_server、API、Home Assistant 与温控逻辑

## 从宿主机程序打开串口时注意

板子的 CH340C 接了自动下载电路（DTR→IO0，RTS→EN）。打开串口时如果程序默认拉高
DTR/RTS，会把板子按进复位或下载模式，表现为「串口打开了但没有任何输出」。

打开前先清掉：

```python
ser.dtr = False
ser.rts = False
ser.open()
```

## 已知限制

| 限制 | 说明 |
|:-----|:-----|
| 串口独占 | 同一时间只能有一个程序打开该端口 |
| 行长 128 字节 | 超长行会被截断 |
| 命令延迟 | 50ms 轮询，实测往返 < 100ms |
| 温度刷新 | DS18B20 每 5 秒更新一次，`temps` 读到的是最近一次值 |
| 转速延迟 | 脉冲计数 4 秒一个周期，刚上电会先显示 0 |
| 无鉴权 | 串口本身没有认证，能插上 USB 就能控制 |
