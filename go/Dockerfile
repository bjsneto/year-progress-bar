FROM golang:1.23-alpine AS build
WORKDIR /src
COPY go.mod main.go ./
RUN CGO_ENABLED=0 go build -trimpath -ldflags="-s -w" -o /year-progress-bar .

FROM alpine:3.21
WORKDIR /workspace
COPY --from=build /year-progress-bar /usr/local/bin/year-progress-bar
ENTRYPOINT ["/usr/local/bin/year-progress-bar"]
