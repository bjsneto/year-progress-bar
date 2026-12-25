package main

import (
	"strings"
	"testing"
	"time"
)

func TestRenderZeroHalfFull(t *testing.T) {
	now := time.Date(2026, 1, 1, 0, 0, 0, 0, time.UTC)
	for _, test := range []struct {
		progress float64
		filled   int
	}{{0, 0}, {0.5, 15}, {1, 30}} {
		if got := strings.Count(render(test.progress, now), "█"); got != test.filled {
			t.Fatalf("progress %.2f: got %d filled characters, want %d", test.progress, got, test.filled)
		}
	}
}

func TestUpdateReadmePreservesContentOutsideMarkers(t *testing.T) {
	result := updateReadme("before\n<!-- PROGRESS:START -->\nold\n<!-- PROGRESS:END -->\nafter\n", "new")
	if !strings.HasPrefix(result, "before\n") || !strings.HasSuffix(result, "after\n") {
		t.Fatalf("content outside markers was not preserved: %q", result)
	}
	if !strings.Contains(result, "<!-- PROGRESS:START -->\nnew\n<!-- PROGRESS:END -->") {
		t.Fatalf("generated block was not replaced: %q", result)
	}
}
