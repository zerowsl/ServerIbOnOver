# 自定义匹配Match3公开的api

<!-- build smaller (<30m) with net10+miniapi+... -->

|      | 描述 | url |
| ---- | ----| ---- |
| ​GET  | 查看是否在正常运行 | /test |
| GET  | 返回当前配置 | /test/settings |
| POST | 修改配置并立即生效不用重启 | /test/settings/change |
