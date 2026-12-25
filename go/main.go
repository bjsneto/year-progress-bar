package main

import (
	"fmt"
	"math"
	"os"
	"path/filepath"
	"strings"
	"time"
)

const (
	barCapacity = 30
	startMarker = "<!-- PROGRESS:START -->"
	endMarker   = "<!-- PROGRESS:END -->"
)

func calculateProgress(now time.Time) float64 {
	now = now.UTC()
	start := time.Date(now.Year(), time.January, 1, 0, 0, 0, 0, time.UTC)
	end := time.Date(now.Year(), time.December, 31, 23, 59, 59, 0, time.UTC)
	progress := now.Sub(start).Seconds() / end.Sub(start).Seconds()
	return math.Max(0, math.Min(1, progress))
}

func render(progress float64, now time.Time) string {
	progress = math.Max(0, math.Min(1, progress))
	filled := int(math.Floor(progress * barCapacity))
	bar := strings.Repeat("█", filled) + strings.Repeat("▁", barCapacity-filled)
	return fmt.Sprintf("{ %s } %.2f%% — %s", bar, progress*100, now.UTC().Format("Mon, 02 Jan 2006 15:04:05 GMT"))
}

func updateReadme(existing, block string) string {
	generated := fmt.Sprintf("%s\n%s\n%s", startMarker, block, endMarker)
	if existing == "" {
		return "# Year Progress Bar — Go\n\n" + generated + "\n"
	}
	start, end := strings.Index(existing, startMarker), strings.Index(existing, endMarker)
	if start >= 0 && end >= start {
		return existing[:start] + generated + existing[end+len(endMarker):]
	}
	return strings.TrimRight(existing, "\r\n") + "\n\n" + generated + "\n"
}

func main() {
	target := "go/README.md"
	if len(os.Args) > 1 {
		target = os.Args[1]
	} else if value := os.Getenv("README_PATH"); value != "" {
		target = value
	}
	now := time.Now().UTC()
	block := render(calculateProgress(now), now)
	existingBytes, err := os.ReadFile(target)
	if err != nil && !os.IsNotExist(err) {
		panic(err)
	}
	if err := os.MkdirAll(filepath.Dir(target), 0755); err != nil {
		panic(err)
	}
	if err := os.WriteFile(target, []byte(updateReadme(string(existingBytes), block)), 0644); err != nil {
		panic(err)
	}
	fmt.Println(block)
}
